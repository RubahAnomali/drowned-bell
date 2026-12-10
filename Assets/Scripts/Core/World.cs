using System;
using System.Collections.Generic;

namespace DrownedBell.Core
{
    public enum Phase { Playing, Dying, Victory }

    public enum GameEventType
    {
        Jump, Land, Dash, Swing, Pogo,
        HitEnemy, EnemyKilled, PlayerHurt, HazardHit, PlayerDied, Respawned,
        LampLit, Rested, WinchPulled, LungTaken, RoomEntered,
        CrabWindup, CrabLunge, JellyWindup, JellyPulse,
        RippleWindup, RippleToll,
        BossAwake, BossSlamWindup, BossSlam, BossRushWindup, BossRush, BossWallHit, BossRainWarn, DripSplash,
        BossHit, BossPhase2, BossDefeated, Victory, GaugeFound, LiftOnline, PumpKeyTaken, PumpSurge, MachineBrace, PipeWarning, BypassOnline,
        DockModelSeen, EngineRecordFound, PadBounce, GovernorLatch, TideReversed, RestLampLit,
        TidekeeperAwake, TidekeeperWindup, TidekeeperStrike, TidekeeperWave, TidekeeperPhase2, TidekeeperDefeated,
        PlayerHealed, MothMark, MothDive, MothLodged, WidowSpread, WidowRing, ArchivistAwake, ArchivistMark, ArchivistLand, ArchivistPhase2, ArchivistDefeated,
        DispatchFound, LedgerFound, DrumKeyTaken, OrderTaken, ChuteRide,
    }

    public struct GameEvent
    {
        public GameEventType Type;
        public Vec2 Pos;
        public int Id;
    }

    /// <summary>
    /// The whole demo as plain C#: no UnityEngine, no rendering. Time moves only through Update(FixedDt), and
    /// everything that happens is reported through Event, so it runs headless in tests.
    /// </summary>
    public sealed class World
    {
        public const float FixedDt = 1f / 60f;
        public const float DeathDelay = 1.6f;
        public const float VictoryDelay = 3.2f;

        public readonly MovementTuning Move;
        public readonly CombatTuning Combat;
        public readonly EnemyTuning Enemies;
        public readonly BossTuning BossT;
        public readonly Level Level;
        public readonly Player Player;
        public readonly List<Enemy> Foes = new List<Enemy>();
        public readonly List<RippleBell> RippleBells = new List<RippleBell>();
        public readonly Boss Boss;
        public readonly int ArenaRoom;
        public PumpMachine Warden { get; private set; }
        public bool GaugeFound { get; private set; }
        public bool BypassOpen { get; private set; }
        public bool LiftOnline { get; private set; }
        public bool PumpKey { get; private set; }
        public TuningWidow Widow { get; private set; }
        public Archivist Archivist { get; private set; }
        public bool DispatchFound { get; private set; }
        public bool LedgerFound { get; private set; }
        public bool DrumKey { get; private set; }
        public bool OrderTaken { get; private set; }
        public Tidekeeper Tidekeeper { get; private set; }
        /// <summary>The two governor latches (Flywheel Cradle, Condenser Bridge), the keeper's record in the Night Watch, the reversed tide, the dock model and the last lamp.</summary>
        public readonly bool[] LatchOpen = new bool[2];
        public bool EngineRecord { get; private set; }
        public bool TideReversed { get; private set; }
        public bool DockModelSeen { get; private set; }
        public bool RestLit { get; private set; }
        bool upHeld;

        public Phase Phase { get; private set; } = Phase.Playing;
        public float Time { get; private set; }
        public int Deaths { get; private set; }
        public int Room { get; private set; }
        public bool LampLit { get; private set; }
        public bool LungTaken { get; private set; }
        public bool GrateOpen => Level.GrateOpen;
        public Vec2 RespawnFeet { get; private set; }
        /// <summary>Seconds of hit-stop requested by the last impact; the game loop consumes it.</summary>
        public float HitStop;
        public event Action<GameEvent> Event;

        float phaseTimer;
        /// <summary>Separate from the death timer so a death in the same frame as the bell's can't overwrite it.</summary>
        float victoryTimer;
        bool victoryPending, victoryDone;

        /// <summary>
        /// The run's random seed. The bosses pick their attacks from it (see Dice), so a new game with a new seed plays a
        /// different fight order, a save keeps its seed, and each attempt mixes in the death count. Tests and tools that
        /// pass no seed all get the same one, so their fights replay exactly.
        /// </summary>
        public int Seed { get; private set; }

        public const int DefaultSeed = 0x5EED;

        public World(MovementTuning move = null, CombatTuning combat = null, EnemyTuning enemies = null, BossTuning boss = null, Level level = null, int seed = DefaultSeed)
        {
            Seed = seed;
            Move = move ?? new MovementTuning();
            Combat = combat ?? new CombatTuning();
            Enemies = enemies ?? new EnemyTuning();
            BossT = boss ?? new BossTuning();
            Level = level ?? Level.Build();
            Player = new Player(Level.PlayerStart, Move, Combat.MaxHealth);
            RespawnFeet = Level.PlayerStart;
            int id = 0;
            foreach (Spawn s in Level.Spawns)
            {
                if (s.Kind == 'W') RippleBells.Add(new RippleBell(s, Level));
                else if (s.Kind == 'p' || s.Kind == 'k' || s.Kind == 'M')
                {
                    var kind = s.Kind == 'M' ? EnemyKind.Warden : s.Kind == 'p' ? EnemyKind.Limpet : EnemyKind.Porter;
                    var machine = new PumpMachine(id++, kind, s.Pos, s.Room);
                    Foes.Add(machine);
                    if (machine.IsWarden) Warden = machine;
                }
                else if (s.Kind == 'N') Foes.Add(new PumpMachine(id++, EnemyKind.Knight, s.Pos, s.Room));
                else if (s.Kind == 'U') Foes.Add(Tidekeeper = new Tidekeeper(id++, s.Pos, s.Room));
                else if (s.Kind == 'O' || s.Kind == 'o') RippleBells.Add(new RippleBell(s, Level));
                else if (s.Kind == 'm') Foes.Add(new InkMoth(id++, s.Pos, s.Room));
                else if (s.Kind == 'w') Foes.Add(Widow = new TuningWidow(id++, s.Pos, s.Room));
                else if (s.Kind == 'Z') Foes.Add(Archivist = new Archivist(id++, s.Pos, s.Room));
                else if (s.Kind == 'T') Foes.Add(new Dummy(id++, s.Pos, s.Room));
                else if (s.Kind == 'c') Foes.Add(new Crab(id++, s.Pos, s.Room, Enemies));
                else Foes.Add(new Jelly(id++, s.Pos, s.Room, Enemies));
            }
            Boss = new Boss(Level.BossSpawn, BossT);
            ReseedBosses();
            ArenaRoom = Level.HasBoss ? Level.RoomIndexAt(new Vec2(Level.BossSpawn.X, Level.BossSpawn.Y + 1f)) : -1;
            Room = Level.RoomIndexAt(Player.Body.Pos);
        }

        public World EnterSluice()
        {
            if (Phase != Phase.Victory || !Level.HasBoss)
                throw new InvalidOperationException("The Sluice Works opens after the Undertoll falls.");
            var next = new World(Move, Combat, Enemies, BossT, SluiceWorks.Build(), Seed);
            next.Time = Time;
            next.Deaths = Deaths;
            next.LungTaken = LungTaken;
            next.Player.MaxHealth = Player.MaxHealth;
            next.Player.Health = Player.MaxHealth;
            return next;
        }

        /// <summary>After the Pump Warden: the next chapter, carrying the upgrades, records, time and deaths.</summary>
        public World EnterArchive()
        {
            if (Phase != Phase.Victory || Chapter != Chapter.Sluice)
                throw new InvalidOperationException("The Sounding Archive opens after the Sluice Works.");
            var next = new World(Move, Combat, Enemies, BossT, SoundingArchive.Build(), Seed);
            next.Time = Time;
            next.Deaths = Deaths;
            next.LungTaken = LungTaken;
            next.GaugeFound = GaugeFound;
            next.Player.MaxHealth = Player.MaxHealth;
            next.Player.Health = Player.MaxHealth;
            return next;
        }

        /// <summary>After the Archivist: the last chapter, carrying the upgrades, records, time and deaths.</summary>
        public World EnterEngine()
        {
            if (Phase != Phase.Victory || Chapter != Chapter.Archive)
                throw new InvalidOperationException("The Tidal Engine opens after the Sounding Archive.");
            var next = new World(Move, Combat, Enemies, BossT, TidalEngine.Build(), Seed);
            next.Time = Time;
            next.Deaths = Deaths;
            next.LungTaken = LungTaken;
            next.GaugeFound = GaugeFound;
            next.DispatchFound = DispatchFound;
            next.LedgerFound = LedgerFound;
            next.Player.MaxHealth = Player.MaxHealth;
            next.Player.Health = Player.MaxHealth;
            return next;
        }

        public Chapter Chapter => Level.Chapter;

        internal void SetEngineFlag(GameEventType what, Vec2 at)
        {
            if (what == GameEventType.DockModelSeen) DockModelSeen = true;
            else if (what == GameEventType.EngineRecordFound) EngineRecord = true;
            else if (what == GameEventType.LiftOnline) LiftOnline = true;
            Emit(what, at);
        }

        internal void OpenLatch(int index)
        {
            LatchOpen[index] = true;
            Emit(GameEventType.GovernorLatch, Level.Latches[index], index);
        }

        /// <summary>The bypass wheel turns once the Tidekeeper is down: the sea gate opens and the nave drains.</summary>
        internal void ReverseTide()
        {
            TideReversed = true;
            Level.GrateOpen = true;
            Emit(GameEventType.TideReversed, Level.Wheel.Value);
        }

        internal void LightRestLamp(Vec2 lamp)
        {
            RestLit = true;
            RespawnFeet = lamp;
            Player.Health = Player.MaxHealth;
            Emit(GameEventType.RestLampLit, lamp);
        }

        internal void SetArchiveFlag(GameEventType what, Vec2 at)
        {
            if (what == GameEventType.DispatchFound) DispatchFound = true;
            else if (what == GameEventType.LedgerFound) LedgerFound = true;
            else if (what == GameEventType.DrumKeyTaken) { DrumKey = true; Level.KeyOpen = true; }
            else if (what == GameEventType.OrderTaken) OrderTaken = true;
            Emit(what, at);
        }

        /// <summary>A lift or chute ride: the diver appears at the other stop.</summary>
        internal void Ride(Vec2 to)
        {
            Player.Place(to, Move);
            Room = Level.RoomIndexAt(Player.Body.Pos);
            Emit(GameEventType.ChuteRide, to);
            Emit(GameEventType.RoomEntered, Player.Body.Pos, Room);
        }

        /// <summary>
        /// What a save keeps of this run. Once the Undertoll is down the Belfry is finished, so the save already
        /// points at the start of the Sluice Works, the same state EnterSluice would build.
        /// </summary>
        public SaveData Snapshot()
        {
            var s = new SaveData { Chapter = Chapter, Time = Time, Deaths = Deaths, Lung = LungTaken, Gauge = GaugeFound, Dispatch = DispatchFound, Ledger = LedgerFound, Seed = Seed };
            if (Chapter == Chapter.Belfry && Level.HasBoss && Boss.Dead)
            {
                s.Chapter = Chapter.Sluice;
                return s;
            }
            // A finished chapter saves as the start of the next one.
            if (Chapter == Chapter.Sluice && Phase == Phase.Victory)
            {
                s.Chapter = Chapter.Archive;
                return s;
            }
            if (Chapter == Chapter.Archive && Phase == Phase.Victory)
            {
                s.Chapter = Chapter.Engine;
                return s;
            }
            s.Lamp = LampLit;
            s.Gate = GrateOpen;
            if (Chapter == Chapter.Engine)
            {
                s.Latch1 = LatchOpen[0];
                s.Latch2 = LatchOpen[1];
                s.EngineRecord = EngineRecord;
                s.KeeperDown = Tidekeeper != null && !Tidekeeper.Alive;
                s.Reversed = TideReversed;
                s.RestLit = RestLit;
            }
            if (Chapter == Chapter.Archive)
            {
                s.DrumKey = DrumKey;
                s.ArchivistDown = Archivist != null && !Archivist.Alive;
                s.Order = OrderTaken;
            }
            if (Chapter == Chapter.Sluice)
            {
                s.Bypass = BypassOpen;
                s.Lift = LiftOnline;
                s.Key = PumpKey;
                s.WardenDown = Warden != null && !Warden.Alive;
            }
            return s;
        }

        /// <summary>Rebuild a run from a save: everything opened stays open, and the diver wakes at the last lamp or lift.</summary>
        public static World Restore(SaveData s, MovementTuning move = null, CombatTuning combat = null, EnemyTuning enemies = null, BossTuning boss = null)
        {
            var w = new World(move, combat, enemies, boss,
                s.Chapter == Chapter.Engine ? TidalEngine.Build() : s.Chapter == Chapter.Sluice ? SluiceWorks.Build() : s.Chapter == Chapter.Archive ? SoundingArchive.Build() : null,
                s.Seed != 0 ? s.Seed : DefaultSeed);
            w.ReseedBosses();
            w.Time = s.Time;
            w.Deaths = s.Deaths;
            w.LungTaken = s.Lung;
            w.Player.MaxHealth = w.Combat.MaxHealth + (s.Lung ? 1 : 0);
            w.LampLit = s.Lamp;
            w.Level.GrateOpen = s.Gate;
            if (s.Lamp) w.RespawnFeet = w.Level.Checkpoint;
            w.GaugeFound = s.Gauge;
            w.DispatchFound = s.Dispatch;
            w.LedgerFound = s.Ledger;
            if (s.Chapter == Chapter.Engine)
            {
                w.LatchOpen[0] = s.Latch1;
                w.LatchOpen[1] = s.Latch2;
                w.EngineRecord = s.EngineRecord;
                w.LiftOnline = s.Latch1 && s.Latch2;
                w.DockModelSeen = s.Lamp;
                if (s.KeeperDown && w.Tidekeeper != null) w.Tidekeeper.Alive = false;
                if (s.Reversed) { w.TideReversed = true; w.Level.GrateOpen = true; }
                w.RestLit = s.RestLit;
                if (s.RestLit && w.Level.LiftLamp is Vec2 rest) w.RespawnFeet = rest;
            }
            if (s.Chapter == Chapter.Archive)
            {
                w.DrumKey = w.Level.KeyOpen = s.DrumKey;
                if (s.ArchivistDown && w.Archivist != null) w.Archivist.Alive = false;
                w.OrderTaken = s.Order;
            }
            if (s.Chapter == Chapter.Sluice)
            {
                w.BypassOpen = s.Bypass;
                w.LiftOnline = s.Lift;
                w.PumpKey = s.Key;
                if (s.WardenDown && w.Warden != null) w.Warden.Alive = false;
                if (s.Lift && w.Level.LiftLamp is Vec2 lift) w.RespawnFeet = lift;
            }
            w.Player.Place(w.RespawnFeet, w.Move);
            w.Player.Health = w.Player.MaxHealth;
            w.Room = w.Level.RoomIndexAt(w.Player.Body.Pos);
            w.ReseedBosses(); // now that the death count is known
            return w;
        }

        /// <summary>Deals every boss a fresh fight order from the run seed and the number of deaths so far.</summary>
        void ReseedBosses()
        {
            Boss.Reseed(Dice.Mix(Seed, 1, Deaths));
            Warden?.Reseed(Dice.Mix(Seed, 2, Deaths));
            Archivist?.Reseed(Dice.Mix(Seed, 3, Deaths));
            Tidekeeper?.Reseed(Dice.Mix(Seed, 4, Deaths));
        }

        public void Emit(GameEventType type, Vec2 pos, int id = 0)
        {
            Event?.Invoke(new GameEvent { Type = type, Pos = pos, Id = id });
        }

        public void Update(float dt, PlayerInput input)
        {
            // Remember where everything stood before this step, so the renderer can blend between steps.
            Player.Body.Prev = Player.Body.Pos;
            Boss.Body.Prev = Boss.Body.Pos;
            foreach (Enemy e in Foes) e.Body.Prev = e.Body.Pos;
            if (Phase == Phase.Dying)
            {
                phaseTimer -= dt;
                if (phaseTimer <= 0f) Respawn();
                return;
            }
            if (Phase == Phase.Victory) return;
            Time += dt;

            PlayerFrame pf = Player.Update(dt, input, Level, Move, Combat);
            Vec2 pp = Player.Body.Pos;
            if (pf.Jumped) Emit(GameEventType.Jump, Player.Body.Feet);
            if (pf.Landed) Emit(GameEventType.Land, Player.Body.Feet);
            if (pf.Dashed) Emit(GameEventType.Dash, pp, Player.Facing);
            if (pf.Swung) Emit(GameEventType.Swing, pp, (int)Player.Attack);

            int room = Level.RoomIndexAt(pp);
            if (room >= 0 && room != Room)
            {
                Room = room;
                Emit(GameEventType.RoomEntered, pp, room);
            }

            Interactables();
            if (Warden != null) SluiceStations(input.Up);
            if (Chapter == Chapter.Archive) SoundingArchive.Stations(this, input.Up, ref upHeld);
            if (Chapter == Chapter.Engine) TidalEngine.Stations(this, input.Up, ref upHeld);
            ResolvePlayerAttack();

            foreach (Enemy e in Foes) if (e.Room == Room) e.Update(this, dt);
            foreach (RippleBell bell in RippleBells) bell.Update(this, dt);
            UpdateArena(dt);

            ResolveDamage();
            Hazards();

            if (Player.Health <= 0) Die();
            bool exitOpen = Chapter == Chapter.Engine ? TideReversed : Chapter == Chapter.Archive ? OrderTaken : GrateOpen && PumpKey;
            if (Phase == Phase.Playing && exitOpen && Level.Outlet is Vec2 outlet && Player.Body.Box.Overlaps(LampBox(outlet)))
            {
                Phase = Phase.Victory;
                Emit(GameEventType.Victory, outlet);
            }
            if (victoryPending && Phase == Phase.Playing)
            {
                victoryTimer -= dt;
                if (victoryTimer <= 0f)
                {
                    victoryPending = false;
                    Phase = Phase.Victory;
                    Emit(GameEventType.Victory, pp);
                }
            }
        }

        // ---- interactables --------------------------------------------------------------------

        public static Aabb LampBox(Vec2 lampFeet) => new Aabb(new Vec2(lampFeet.X, lampFeet.Y + 1f), new Vec2(0.9f, 1f));
        public static Aabb WinchBox(Vec2 winchFeet) => new Aabb(new Vec2(winchFeet.X, winchFeet.Y + 0.7f), new Vec2(0.45f, 0.7f));
        public static Aabb LungBox(Vec2 lungFeet) => new Aabb(new Vec2(lungFeet.X, lungFeet.Y + 0.5f), new Vec2(0.4f, 0.45f));

        void Interactables()
        {
            Aabb pb = Player.Body.Box;
            if (pb.Overlaps(LampBox(Level.Checkpoint)))
            {
                if (!LampLit)
                {
                    LampLit = true;
                    if (!LiftOnline) RespawnFeet = Level.Checkpoint;
                    Player.Health = Player.MaxHealth;
                    Emit(GameEventType.LampLit, Level.Checkpoint);
                }
                else if (Player.Health < Player.MaxHealth)
                {
                    Player.Health = Player.MaxHealth;
                    Emit(GameEventType.Rested, Level.Checkpoint);
                }
            }
            if (Level.HasHeart && !LungTaken && pb.Overlaps(LungBox(Level.Heart)))
            {
                LungTaken = true;
                Player.MaxHealth += 1;
                Player.Health = Player.MaxHealth;
                Emit(GameEventType.LungTaken, Level.Heart);
            }
        }

        void SluiceStations(bool up)
        {
            Vec2 feet = Player.Body.Feet;
            bool near(Vec2 p) => MathF.Abs(feet.X - p.X) < 1f && MathF.Abs(feet.Y - p.Y) < 1.25f;
            if (!GaugeFound && near(Level.Record.Value))
            {
                GaugeFound = true;
                Emit(GameEventType.GaugeFound, Level.Record.Value);
            }
            Vec2 lift = Level.LiftLamp.Value;
            if (near(lift) && (!LiftOnline || Player.Health < Player.MaxHealth))
            {
                LiftOnline = true;
                RespawnFeet = lift;
                Player.Health = Player.MaxHealth;
                Emit(GameEventType.LiftOnline, lift);
            }
            if (!BypassOpen && near(SluiceWorks.WellStop))
            {
                BypassOpen = true;
                Emit(GameEventType.BypassOnline, SluiceWorks.WellStop);
            }
            if (!Warden.Alive && !PumpKey && near(new Vec2(Warden.Home.X, Warden.Body.Bottom)))
            {
                PumpKey = true;
                Emit(GameEventType.PumpKeyTaken, Warden.Home);
            }
            if (up && !upHeld)
            {
                Vec2? target = null;
                if (near(SluiceWorks.TrapLift)) target = SluiceWorks.WellStop;
                else if (near(SluiceWorks.WellStop) || (LiftOnline && near(lift))) target = Level.Checkpoint;
                else if (near(Level.Checkpoint) && (LiftOnline || BypassOpen)) target = LiftOnline ? lift : SluiceWorks.WellStop;
                if (target.HasValue)
                {
                    Player.Place(target.Value, Move);
                    Room = Level.RoomIndexAt(Player.Body.Pos);
                    Emit(GameEventType.RoomEntered, Player.Body.Pos, Room);
                }
            }
            upHeld = up;
        }

        // ---- combat ---------------------------------------------------------------------------

        void ResolvePlayerAttack()
        {
            if (!Player.AttackActive(Combat)) return;
            Aabb hit = Player.AttackBox(Combat, Move);
            int swing = Player.SwingId;
            bool connected = false;

            foreach (Enemy e in Foes)
            {
                if (e.Room != Room || !e.Alive || !hit.Overlaps(e.Body.Box)) continue;
                if (e.TakeHit(this, swing, 1, Player.Body.Pos.X))
                {
                    connected = true;
                    if (e.IsBoss) BossHitLanded();
                    HitStop = Combat.HitStop;
                    Emit(GameEventType.HitEnemy, e.Body.Pos, e.Id);
                }
            }
            if (ArenaRoom >= 0 && Room == ArenaRoom && hit.Overlaps(Boss.Body.Box) && Boss.TakeHit(this, swing, 1))
            {
                connected = true;
                BossHitLanded();
                HitStop = Boss.Dead ? 0.12f : Combat.HitStop;
            }
            // The winch, and spikes for a down-swing pogo, also count as something to hit.
            if (!Level.GrateOpen && hit.Overlaps(WinchBox(Level.Lever)))
            {
                Level.GrateOpen = true;
                connected = true;
                Emit(GameEventType.WinchPulled, Level.Lever);
            }
            if (Chapter == Chapter.Engine) TidalEngine.OnPlayerHit(this, hit, ref connected);
            bool pogoSpikes = Player.Attack == AttackDir.Down && Level.TouchesSpikes(hit);
            if ((connected || pogoSpikes) && !Player.SwingConnected)
            {
                Player.OnSwingHit(Combat);
                if (Player.Attack == AttackDir.Down) Emit(GameEventType.Pogo, Player.Body.Feet);
            }
        }

        int bossHits;

        /// <summary>Every BossT.HealEveryHits landed hits on a boss restore one mask.</summary>
        void BossHitLanded()
        {
            if (++bossHits < BossT.HealEveryHits) return;
            bossHits = 0;
            if (Player.Health >= Player.MaxHealth || Player.Health <= 0) return;
            Player.Health++;
            Emit(GameEventType.PlayerHealed, Player.Body.Pos, Player.Health);
        }

        void ResolveDamage()
        {
            if (Player.Invuln > 0f || Phase != Phase.Playing) return;
            Aabb pb = Player.Body.Box;
            if (Chapter == Chapter.Archive && SoundingArchive.InUndertow(Room))
            {
                float left = SoundingArchive.BasinLeft(Room);
                float height = SoundingArchive.TideHeight(Time);
                if (height >= 1f && pb.MaxX > left && pb.MinX < left + SoundingArchive.BasinWidth &&
                    pb.MinY < SoundingArchive.UndertowFloor + height)
                {
                    HurtPlayer(pb.Center.X < left + SoundingArchive.BasinWidth / 2f ? left + SoundingArchive.BasinWidth : left);
                    return;
                }
            }
            foreach (Enemy e in Foes)
            {
                if (e.Room != Room || !e.Alive) continue;
                if (e.Harmful && pb.Overlaps(e.Body.Box)) { HurtPlayer(e.Body.Pos.X, e.ContactDamage); return; }
                if (e.TryAttackBox(out Aabb box) && pb.Overlaps(box)) { HurtPlayer(e.Body.Pos.X, e.AttackDamage); return; }
                if (e is Jelly j && j.RingHits(Player.Body.Pos)) { HurtPlayer(e.Body.Pos.X); return; }
            }
            foreach (Enemy e in Foes)
            {
                if (e.Room != Room) continue;
                if (e is TuningWidow tw && HitByWave(tw.Waves, pb)) return;
                if (e is Archivist ar && HitByWave(ar.Waves, pb)) return;
                if (e is Tidekeeper tk && HitByWave(tk.Waves, pb)) return;
            }
            foreach (RippleBell bell in RippleBells)
                if (!bell.Harmless && HitByWave(bell.Waves, pb)) return;
            foreach (Vec2 vent in Level.Vents)
            {
                if (SluiceWorks.VentAt(Time, vent) == VentState.Blowing && pb.Overlaps(SluiceWorks.JetBox(vent)))
                {
                    HurtPlayer(vent.X);
                    return;
                }
            }
            if (ArenaRoom < 0 || Room != ArenaRoom) return;
            if (Boss.Harmful && pb.Overlaps(Boss.Body.Box)) { HurtPlayer(Boss.Body.Pos.X, BossT.ContactDamage); return; }
            if (HitByWave(Boss.Waves, pb)) return;
            foreach (Drip d in Boss.Drips)
                if (d.Falling && pb.Overlaps(Boss.DripBox(d))) { HurtPlayer(d.X); return; }
        }

        bool HitByWave(List<Shockwave> waves, Aabb player)
        {
            foreach (Shockwave wave in waves)
            {
                if (!player.Overlaps(Boss.WaveBox(wave, BossT))) continue;
                HurtPlayer(wave.X - wave.Dir);
                return true;
            }
            return false;
        }

        public void HurtPlayer(float fromX, int damage = 1)
        {
            if (Player.Invuln > 0f || Phase != Phase.Playing) return;
            Player.Health -= damage;
            Player.Hurt(fromX, Combat);
            HitStop = Combat.HitStop * 1.6f;
            Emit(GameEventType.PlayerHurt, Player.Body.Pos, Player.Health);
        }

        /// <summary>Spikes: lose a mask (unless still invulnerable) and go back to the last safe ledge.</summary>
        void Hazards()
        {
            if (Phase != Phase.Playing) return;
            var shrunk = new Aabb(Player.Body.Pos, new Vec2(Player.Body.Half.X - 0.08f, Player.Body.Half.Y - 0.08f));
            if (!Level.TouchesSpikes(shrunk)) return;
            if (Player.Invuln <= 0f) Player.Health -= 1;
            Emit(GameEventType.HazardHit, Player.Body.Pos, Player.Health);
            if (Player.Health <= 0) return;
            Vec2 safe = Player.LastSafe;
            Player.Place(new Vec2(safe.X, safe.Y - Player.Body.Half.Y), Move);
            Player.Stun = Combat.HazardStun;
            Player.Invuln = Combat.InvulnTime;
        }

        // ---- arena, death, respawn ------------------------------------------------------------

        void UpdateArena(float dt)
        {
            if (ArenaRoom < 0) return; // the test room has no arena
            RoomInfo arena = Level.Rooms[ArenaRoom];
            if (!Boss.Dead && !Boss.Awake && Room == ArenaRoom && Player.Body.Grounded && Player.Body.Pos.Y < arena.MaxY - 4f)
            {
                Level.DoorsLocked = true;
                Boss.Awaken(this);
            }
            if (Room == ArenaRoom || Boss.Awake) Boss.Update(this, dt);
            if (Boss.Dead && Level.DoorsLocked) Level.DoorsLocked = false;
            // However the bell falls, the run ends a few seconds later.
            if (Boss.Dead && !victoryPending && !victoryDone)
            {
                victoryPending = true;
                victoryDone = true;
                victoryTimer = VictoryDelay;
            }
        }

        void Die()
        {
            if (Phase != Phase.Playing) return;
            Phase = Phase.Dying;
            phaseTimer = DeathDelay;
            Deaths++;
            Emit(GameEventType.PlayerDied, Player.Body.Pos, Deaths);
        }

        /// <summary>
        /// Back to the lamp at full health. Ordinary enemies and an unfinished boss fight reset; the opened
        /// grate, the lit lamp and a taken Brass Lung stay as they are for the rest of the run.
        /// </summary>
        public void Respawn()
        {
            Player.Place(RespawnFeet, Move);
            Player.Health = Player.MaxHealth;
            bossHits = 0;
            foreach (Enemy e in Foes) if ((e != Warden && e != Archivist && e != Tidekeeper) || e.Alive) e.Reset();
            foreach (RippleBell bell in RippleBells) bell.Reset();
            if (!Boss.Dead) Boss.Reset();
            // Every attempt at a boss plays a new order: the death count is part of what the dice are seeded with.
            ReseedBosses();
            Level.DoorsLocked = false;
            Phase = Phase.Playing;
            HitStop = 0f;
            Room = Level.RoomIndexAt(Player.Body.Pos);
            Emit(GameEventType.Respawned, Player.Body.Pos);
        }
    }
}
