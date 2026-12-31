namespace RTFrontier.Mechanics
{
    /// <summary>
    /// Talent/ability definitions for RTFrontier companions.
    /// These are modeled after Kingmaker BlueprintFeature/BlueprintAbility patterns
    /// and define the mechanical effects that companions bring to the campaign.
    /// </summary>
    public static class RTFrontierTalents
    {
        //====================================================================
        // Gauge definitions
        //====================================================================

        /// <summary>
        /// Fury/Patience gauge for the T'au Fireblade.
        /// Range: -100 (Fury) .. 0 (Neutral) .. +100 (Patience).
        /// Starts at 0. Max 4 stacks per side.
        /// Soft cap at +/-75; lockout at +/-100 (1 round), then auto-decay to +/-60.
        /// </summary>
        public enum RTFFuryPatienceGaugeState
        {
            Fury_100,  // -100: maximum Fury
            Fury_75,   // -75: soft cap
            Fury_50,   // -50
            Fury_25,   // -25
            Neutral_0, // 0: neutral
            Patience_25,  // +25
            Patience_50,  // +50
            Patience_75,  // +75: soft cap
            Patience_100  // +100: maximum Patience
        }

        /// <summary>
        /// Kunnin'/Brutal gauge for the Ork Kommando.
        /// Kunnin' represents stealth/cover/flank benefits.
        /// Brutal represents melee damage/crit/movement.
        /// </summary>
        public enum RTFKunninBrutalGaugeState
        {
            Kunnin_100,  // 100: maximum Kunnin'
            Kunnin_75,   // 75: soft cap
            Kunnin_50,   // 50
            Kunnin_25,   // 25
            Neutral_0,   // 0: neutral
            Brutal_25,   // 25
            Brutal_50,   // 50
            Brutal_75,   // 75: soft cap
            Brutal_100   // 100: maximum Brutal
        }

        //====================================================================
        // Fireblade talents (expanded suite)
        //====================================================================

        /// <summary>
        /// Fireblade Killing Blow - mobile ranged dash with autofire at high Fury.
        /// 2 AP, once per round (or 2-round cooldown). Straight-line dash, cannot
        /// pass through enemies/terrain. Single shot by default; at high Fury, short
        /// burst (2 shots, reduced accuracy). Eogun-style: high-Fury commitment adds
        /// a vulnerability debuff.
        /// </summary>
        public class RTFFirebladeKillingBlow
        {
            public const int AP_COST = 2;
            public const int COOLDOWN_ROUNDS = 2;
            public const int BURST_SHOTS_AT_FURY = 2; // At high Fury, fire 2 shots
            public const float BURST_ACCURACY_PENALTY = 0.7f; // Reduced accuracy for burst
            public const int MAX_MOVE_TILES = 8; // Dash distance
            // Eogun-inspired commitment: using high-Fury autofire leaves the Fireblade
            // vulnerable to opportunity attacks until the start of their next turn.
            public const bool HIGH_FURY_VULNERABILITY = true;
        }

        /// <summary>
        /// Returns true if the action should auto-fire at high Fury.
        /// </summary>
        public static bool ShouldAutoFireAtFury(RTFFuryPatienceGaugeState gauge) =>
            gauge switch
            {
                RTFFuryPatienceGaugeState.Fury_100 => true,
                RTFFuryPatienceGaugeState.Fury_75 => true,
                _ => false
            };

        /// <summary>Returns the burst shot count based on gauge state.</summary>
        public static int BurstShotCount(RTFFuryPatienceGaugeState gauge) =>
            ShouldAutoFireAtFury(gauge) ? RTFFirebladeKillingBlow.BURST_SHOTS_AT_FURY : 1;

        /// <summary>
        /// Fireblade Patient Hunter - Overwatch cone + deadeye precision at high Patience.
        /// 1 AP to enter. Cone 60°, range ~8 tiles, until start of next turn.
        /// Capped at 1-2 reactions per round. Deadeye at high Patience: +10 accuracy
        /// on first Overwatch shot, ignores partial cover.
        /// Eogun-inspired: deadeye provides a stacking accuracy buff that refreshes
        /// each turn the stance is maintained.
        /// </summary>
        public class RTFFirebladePatientHunter
        {
            public const int AP_COST = 1;
            public const int CONE_ANGLE_DEGREES = 60;
            public const int CONE_RANGE_TILES = 8;
            public const int MAX_REACTIONS_PER_ROUND = 2;
            public const int DEADEYE_ACCURACY_BONUS = 10;
            public const bool DEADEYE_IGNORES_PARTIAL_COVER = true;
            // Eogun-inspired: deadeye precision stacks up to 3 times, refreshing each turn.
            public const int DEADEYE_STACK_CAP = 3;
            public const int DEADEYE_STACK_INCREMENT = 10; // +10 accuracy per stack

            /// <summary>Returns true if deadeye precision applies at this gauge state.</summary>
            public static bool HasDeadeyePrecision(RTFFuryPatienceGaugeState gauge) =>
                gauge switch
                {
                    RTFFuryPatienceGaugeState.Patience_100 => true,
                    RTFFuryPatienceGaugeState.Patience_75 => true,
                    _ => false
                };

            /// <summary>Returns the accuracy bonus from deadeye stacks at this gauge.</summary>
            public static int DeadeyeAccuracyBonus(RTFFuryPatienceGaugeState gauge) =>
                HasDeadeyePrecision(gauge) ? DEADEYE_STACK_INCREMENT * (DEADEYE_STACK_CAP < 1 ? DEADEYE_STACK_CAP : 1) : 0;
        }

        /// <summary>
        /// Fireblade For the Greater Good! - team accuracy buff.
        /// 1 AP, radius ~6 tiles, +10 accuracy/small damage bonus for 1 round.
        /// 3-round cooldown. Does not stack with itself.
        /// Eogun-inspired: the buff can be recast early to refresh duration at cost of 1 AP.
        /// </summary>
        public class RTFFirebladeGreaterGood
        {
            public const int AP_COST = 1;
            public const int RADIUS_TILES = 6;
            public const int ACCURACY_BONUS = 10;
            public const int DAMAGE_BONUS = 2; // small damage bonus
            public const int COOLDOWN_ROUNDS = 3;
            public const bool DOES_NOT_STACK = true;
            // Eogun-inspired: early recast refreshes duration but costs additional 1 AP.
            public const bool CAN_EARLY_RECAST = true;
        }

        /// <summary>
        /// Fireblade Mark - marks a target for allied accuracy.
        /// Costs 1 AP or replaces an attack. One marked target at a time.
        /// +5 accuracy for allies against that target. Recasting moves the mark.
        /// Eogun-inspired: marking a target grants the Fireblade a small damage bonus
        /// against the marked target, representing focused fire coordination.
        /// </summary>
        public class RTFFirebladeMark
        {
            public const int AP_COST = 1; // or 0 if it replaces an attack
            public const int ACCURACY_BONUS_FOR_ALLIES = 5;
            public const int MAX_MARKED_TARGETS = 1;
            public const bool REPLACES_ATTACK = false; // set true if it replaces an attack
            public const int RECORD_COOLDOWN_AFTER_CAST = 1; // rounds
            // Eogun-inspired: marked target vulnerability - Fireblade deals +5% damage
            /// against the marked target, scaling with gauge state.
            public const int DAMAGE_BONUS_AGAINST_MARKED = 5;
        }

        /// <summary>
        /// Fireblade T'au Fire Caste gear rule.
        /// No penalty on T'au Support Systems/Pulse weapons.
        /// Partial penalty on Imperial gear: -10 accuracy unless Adaptability is active.
        /// Adaptability removes penalty or halves it.
        /// Jam is deterministic: on repeated autofire or reload condition.
        /// Eogun-inspired: penalty applies only to non-Tau energy weapons; kinetic
        /// Imperial weapons have reduced but not eliminated penalties.
        /// </summary>
        public class RTFFirebladeTauGearRule
        {
            public const bool NO_PENALTY_ON_TAU_GEAR = true;
            public const int IMPERIAL_GEAR_ACCURACY_PENALTY = 10; // -10 accuracy
            public const bool ADAPTABILITY_REMOVES_PENALTY = true;
            public const bool ADAPTABILITY_HALVES_PENALTY = false;
            public const bool JAM_IS_DETERMINISTIC = true;
            public const int JAM_AUTOFIRE_TRIGGERS = 3; // after N autofire actions
            // Eogun-inspired: partial penalty on Aeldari gear even with Adaptability
            // (halved, not removed), representing exotic targeting systems.
            public const bool PENALTY_HALVES_ON_AELDARI_GEAR = true;
        }

        /// <summary>
        /// Fireblade Center Balance - resets Fury/Patience gauge to 0.
        /// 1 AP, returns gauge to 0, once per 2 rounds (or once per encounter).
        /// Grants no offensive buff on the same turn.
        /// Eogun-inspired: resetting the gauge grants a small temporary resource
        /// (1 extra AP or +5% damage) that lasts until the end of the turn.
        /// </summary>
        public class RTFFirebladeCenterBalance
        {
            public const int AP_COST = 1;
            public const int COOLDOWN_ROUNDS = 2; // once per 2 rounds
            public const bool GRANTS_OFFENSIVE_BUFF = false;
            // Eogun-inspired: gauge reset grants 1 bonus AP for non-attack actions this turn.
            public const bool GRANTS_BONUS_AP = true;
        }

        /// <summary>
        /// Fireblade Drone Controller - persistent drone with protocols.
        /// MVP: 3 protocols (Gun, Shield, Marker). One drone action per round, 1 AP.
        /// Drone HP scales with Fireblade level. If destroyed, redeploy out-of-combat.
        /// Protocol switching: out of combat free, in combat 1 AP with 1-round cooldown.
        /// Only one protocol active at a time.
        /// Eogun-inspired: drone has its own simple AI with prioritized actions and
        /// passive defensive behaviors, not just a stat stick.
        /// </summary>
        public class RTFFirebladeDroneController
        {
            // MVP: 3 protocols - Gun, Shield, Marker
            public const int PROTOCOL_GUN = 0;
            public const int PROTOCOL_SHIELD = 1;
            public const int PROTOCOL_MARKER = 2;

            public const int MVP_PROTOCOL_COUNT = 3; // Gun/Shield/Marker

            public const int Drone_AP_COST = 1; // to switch protocol or take action
            public const int Drone_COOLDOWN_ROUNDS = 1; // between protocol switches in combat
            public const int Drone_HP_SCALING_PER_LEVEL = 10; // HP per Fireblade level
            public const int Drone_DAMAGE = 40; // base drone weapon damage (50% of Fireblade)

            /// <summary>Returns true if the drone can act this round.</summary>
            public static bool CanDroneActThisRound(int roundsSinceLastAction) =>
                roundsSinceLastAction >= Drone_COOLDOWN_ROUNDS;

            /// <summary>Drone damage as percentage of Fireblade's damage.</summary>
            public static float DroneDamagePercentage() => 0.5f; // 50% of Fireblade's damage

            // Eogun-inspired drone passive abilities
            public const int DRONE_PASSIVE_AURA_RADIUS = 3; // tiles - allies gain minor buffs
            public const bool DRONE_SHIELD_ABSORB_DAMAGE = true; // absorbs a small % of damage
            public const int DRONE_SHIELD_ABSORB_PERCENT = 10; // 10% of incoming damage
            public const bool DRONE_MARKER_EXPLOIT_CAP = true; // cap applications per round
        }

        /// <summary>
        /// Fireblade Gun Drone - fires a pulse carbine shot.
        /// Reduced damage, no ability mimicry. One shot per round maximum.
        /// Eogun-inspired: gun drone has a small chance to apply suppress fire,
        /// reducing enemy accuracy against allies.
        /// </summary>
        public class RTFFirebladeGunDrone
        {
            public const int DAMAGE = 40; // base damage
            public const int MAX_SHOTS_PER_ROUND = 1; // one shot only
            public const bool MIMICS_FIREBLADE_ACTIONS = false; // MVP: no mimicry
            // Eogun-inspired: suppress fire chance - on hit, -10 enemy accuracy next turn.
            public const bool GUN_DRONE_SUPPRESS_ON_HIT = true;
            public const float GUN_DRONE_SUPPRESS_CHANCE = 0.2f; // 20% chance
        }

        /// <summary>
        /// Fireblade Marker Drone - applies a single marked/exploit effect once per round on hit.
        /// Cap and no stacking beyond existing Operative rules.
        /// Eogun-inspired: marker drone's exploit effect has a duration and can
        /// refresh with each successful application, representing target exploitation.
        /// </summary>
        public class RTFFirebladeMarkerDrone
        {
            public const int MAX_APPLICATIONS_PER_ROUND = 1;
            public const bool DOES_STACK_BEYOND_OPERATIVE_RULES = false;
            public const int EXPLOIT_EFFECT_DURATION = 3; // rounds
            // Eogun-inspired: exploit effect duration refreshes on each application
            /// up to the cap, representing persistent target marking.
            public const bool EXPLOIT_EFFECT_REFRESHES = true;
        }

        /// <summary>
        /// Fireblade Shield Drone - provides defensive aura/cover.
        /// Eogun-inspired: shield drone has a reactive ability that intercepts
        /// a single attack per round, redirecting damage to itself.
        /// </summary>
        public class RTFFirebladeShieldDrone
        {
            // Defensive properties - MVP baseline
            // Eogun-inspired: reactive intercept - once per round, if an ally within
            // 3 tiles is hit by an attack, the drone takes the hit instead (half damage).
            public const bool REACTIVE_INTERCEPT = true;
            public const int REACTIVE_INTERCEPT_CHANCE = 50; // 50% chance to intercept
            public const float REACTIVE_INTERCEPT_DAMAGE_REDUCTION = 0.5f; // half damage
        }

        //====================================================================
        // Kommando talents (expanded suite)
        //====================================================================

        /// <summary>
        /// Ork Kommando Get Stuck In! - vents Kunnin' gauge to restore AP.
        /// Once per round, restore 1 AP when gauge threshold met. Does not restore 2+ AP.
        /// Eogun-inspired: venting the gauge also applies a temporary armor shatter
        /// debuff to nearby enemies, representing crude Ork tactical brilliance.
        /// </summary>
        public class RTFKommandoGetStuckIn
        {
            public const int AP_RESTORED = 1; // 1 AP, not 2+
            public const int KUNNIN_THRESHOLD = 50; // gauge must be at least 50
            public const int USES_PER_ROUND = 1; // once per round
            // Eogun-inspired: venting the Kunnin' gauge applies Armor Shatter -5% to
            // enemies within 2 tiles until start of Kommando's next turn.
            public const bool VENT_APPLIES_ARMOR_SHATTER = true;
            public const int VENT_ARMOR_SHATTER_PERCENT = 5; // -5% armor
        }

        /// <summary>
        /// Ork Kommando Rokkit Jump + Red Button Override.
        /// Mobility + AoE + free Choppa strike at high Brutal.
        /// 2-round cooldown. Free strike once per combat (or only on target hit by blast).
        /// Self-burn capped: cannot reduce below 1 HP, or fixed modest self-damage.
        /// Eogun-inspired: at maximum Brutal, the free strike also applies a knockdown,
        /// and the self-damage is a fixed 5 HP regardless of current HP state.
        /// </summary>
        public class RTFKommandoRokkitJump
        {
            public const int COOLDOWN_ROUNDS = 2;
            public const int SELF_DAMAGE_FIXED = 5; // fixed modest self-damage if below 1 HP cap
            public const bool HP_CAP_PREVENTS_DEATH = true; // cannot reduce below 1 HP
            public const bool FREE_STRIKE_ONCE_PER_COMBAT = true;
            public const bool FREE_STRIKE_ONLY_ON_TARGET_HIT_BY_BLAST = false; // set true for stricter limit
            // Eogun-inspired: at max Brutal, free strike also applies Knockdown (enemy
            // cannot move until start of next turn) on a successful hit.
            public const bool HIGH_BRUTAL_KNOCKDOWN = true;
            public const int FREE_STRIKE_KNOCKDOWN_DURATION = 1; // round
        }

        /// <summary>
        /// Ork Kommando Kunnin' Ambush - smoke + break target lock + guaranteed crit.
        /// Once per combat (or 3-round cooldown). Guaranteed crit only on the next attack.
        /// Verify smoke/LOS and AI target-lock patches are feasible in-engine.
        /// Eogun-inspired: the guaranteed crit also applies a wound bleed effect,
        /// dealing +2 temp wounds on the crit hit, representing dirty Freebooter tactics.
        /// </summary>
        public class RTFKommandoKunninAmbush
        {
            public const int USES_PER_COMBAT = 1; // once per combat
            public const int COOLDOWN_ROUNDS = 3; // stricter: 3-round cooldown
            public const bool GUARANTEED_CRIT_ON_NEXT_ATTACK = true;
            public const bool APPLIES_SMOKE = true;
            public const bool BREAKS_TARGET_LOCK = true;
            // Eogun-inspired: guaranteed crit also applies +2 temporary wounds on the
            // hit, representing the Kommando's vicious Freebooter fighting style.
            public const int GUARANTEED_CRIT_TEMP_WOUNDS = 2;
        }

        /// <summary>
        /// Ork Kommando Grot/Stikkbomb Rig - Smokebomb/Tankbusta/Grot Oiler.
        /// Jam-clearing depends on whether a jam mechanic exists.
        /// Eogun-inspired: the Rig has multiple sidegrade options with distinct
        /// tactical purposes, modeled after Eogun's modular approach to officer abilities.
        /// </summary>
        public class RTFKommandoGrotStikkbombRig
        {
            public const bool JAM_MECHANIC_EXISTS = false; // determine based on game build
            public const int SMOKE_DURATION_ROUNDS = 3;
            public const bool TANKBUSTA_ARMOR_SHATTER = true; // shatter armor on hit
            public const int GROT_OILER_ATTACK_BONUS = 5; // small attack bonus
            // Eogun-inspired: three distinct Rig sidegrades, each with its own tactical role:
            public const int RIG_SMOKEBOMB = 0; // smoke obscuration, enemy -10% accuracy
            public const int RIG_TANKBUSTA = 1; // armor shatter on hit
            public const int RIG_GROT_OILER = 2; // jam clearing, +5 attack bonus
            // Sidegrade switching: out of combat free, in combat 1 AP with 1-round cooldown.
            public const int RIG_SWITCH_AP_COST = 1;
            public const int RIG_SWITCH_COOLDOWN_ROUNDS = 1;
        }

        //====================================================================
        // Provisional companion talents (expanded full suites)
        //====================================================================

        /// <summary>
        /// Ironhead Squat Prospector talents - EXPANDED FULL SUITE.
        /// Heavy armor/industrial tools without Strength reqs or Dodge penalties.
        /// Permanent armor/deflection shatter on bosses capped for encounter (limited stacks).
        /// Cover destruction per combat (not permanent). Immunities conditional/talent-based.
        /// Eogun-inspired: added passive talents and tactical utilities modeled after
        /// Eogun's extensive Officer talent suite, with conditional immunities and
        /// synergy passives that interact with team mechanics.
        /// </summary>
        public class RTFSquatProspectorTalents
        {
            public const bool NO_STRENGTH_REQS = true;
            public const bool NO_DODGE_PENALTIES = true; // -1 base MP removed
            public const int ARMOR_DEFLECTION_SHATTER_STACKS_PER_ENCOUNTER = 3; // capped
            public const bool SHATTER_LASTS_ENCOUNTER = true; // not permanent
            public const int COVER_DESTRUCTION_PER_COMBAT = 2; // limited stacks
            public const bool IMMUNITIES_CONDITIONAL = true; // talent-based, not broad
            // Eogun-inspired passive: Squat Prospector gains +2 Resolve while below
            // 50% wounds, representing dogged determination.
            public const bool GAINS_RESOLVE_BELOW_HALF_WOUNDS = true;
            // Eogun-inspired passive: Two-handed industrial tools gain +10% armor
            /// penetration on attacks against fortified targets (bosses, structures).
            public const bool TOOLS_ARMOR_PENETRATION_FORTIFIED = true;
            // Eogun-inspired passive: When an ally critically hits an enemy near the
            /// Prospector, the Prospector gains 1 temporary wound (shared grit).
            public const bool SHARED_GRIT_ON_CRIT = true;
        }

        /// <summary>
        /// Transubstantial Initiate talents - EXPANDED FULL SUITE.
        /// Partial immunity to smoke/darkness/fog/blind only while Warp-Sight stance active.
        /// WP drain/armor bypass replaces (not adds) Blade Dancer stats. Cap at once per round.
        /// Armor bypass/Willpower drain once per round. Bosses have stagger immunity.
        /// Eogun-inspired: added passive talents for warp-precognition synergy with
        /// Force Swords and divination abilities, conditional immunities that scale
        /// with encounter type, and passive buffs that interact with ally abilities.
        /// </summary>
        public class RTFInitiateTalents
        {
            public const bool PARTIAL_SMOKE_DARKNESS_IMMUNITY = true; // only while Warp-Sight active
            public const bool WP_DRAIN_ARMOR_BYPASS_REPLACES = true; // replaces not adds
            public const int ARMOR_BYPASS_CAP_PER_ROUND = 1; // once per round
            public const int WILLPOWER_DRAIN_CAP_PER_ROUND = 1; // once per round
            public const bool BOSS_STAGGER_IMMUNITY = true;
            // Eogun-inspired passive: While Warp-Sight is active, allies within 3 tiles
            // gain +5% resistance to fear and panic effects, representing warp-presence.
            public const bool WARP_SIGHT_AURA_ALLIES = true;
            // Eogun-inspired passive: Blade Dancer abilities scale with Warp-Sight stance,
            /// granting +10% crit confirmation chance on Force Sword attacks while stance is active.
            public const bool BLADE_DANCER_SCALING_WITH_WARP_SIGHT = true;
            // Eogun-inspired passive: When the Initiate damages an enemy with a Force Sword,
            /// the enemy's veil degradation increases by 2, representing warp exposure.
            public const int FORCE_SWORD_VEIL_INCREASE = 2;
        }

        /// <summary>
        /// Ex-Militarum Vox-Operator talents - EXPANDED FULL SUITE.
        /// Officer orders bypass range and LOS from full cover - but within vox-link radius.
        /// Fire for Effect! limited uses/cooldown (e.g., 2 uses per combat).
        /// Danger Close Coordinates: single marked attack per round, scatter/friendly-fire risk.
        /// Jamming Static channels vox between encounters.
        /// Eogun-inspired: added passive talents for vox network coordination, order
        /// buffs that scale with squad composition, and passive abilities that represent
        /// the Vox-Operator's role as backline comms relay and artillery spotter.
        /// </summary>
        public class RTVoxOperatorTalents
        {
            public const int VOX_LINK_RADIUS_TILES = 6; // within which orders bypass LOS
            public const int FIRE_FOR_EFFECT_USES_PER_COMBAT = 2; // limited uses
            public const int DANGER_CLOSE_MARKED_ATTACKS_PER_ROUND = 1; // one per round
            public const bool DANGER_CLOSE_SCATTER = true; // scatter risk
            public const bool DANGER_CLOSE_FRIENDLY_FIRE_RISK = true;
            public const int JAMMING_STATIC_CHANNELS_PER_ENCOUNTER = 1;
            // Eogun-inspired passive: Vox Operator's presence expands the vox link radius
            // by 2 tiles for all allies, representing improved network coordination.
            public const int VOX_LINK_RADIUS_BONUS = 2;
            // Eogun-inspired passive: Allies under Fire for Effect! have their mortar
            /// scatter reduced by half, representing coordinated vox adjustments.
            public const bool FIRE_FOR_EFFECT_SCATTER_HALF = true;
            // Eogun-inspired passive: Danger Close Coordinates no longer has friendly-fire
            /// risk when the target is marked by another ally, representing battle-line coordination.
            public const bool DANGER_CLOSE_NO_FRIENDLY_FIRE_ON_MARKED = true;
        }

        /// <summary>
        /// Imperial Navy Breacher talents - EXPANDED FULL SUITE.
        /// Immune forced movement/prone/explosion knockback while shield equipped.
        /// Shield-wall converting blocked hits to allied temp wounds capped per round.
        /// Hold the Bulkhead temp wounds per round capped. Phalanx Discipline progression.
        /// Eogun-inspired: added passive talents for shield-wall synergy with ally
        /// abilities, conditional immunities that interact with team formation, and
        /// passive progression that mirrors Eogun's Finest Hour! upgrade structure.
        /// </summary>
        public class RTNavyBreacherTalents
        {
            public const bool IMMUNE_FORCED_MOVEMENT_WHILE_SHIELD_EQUIPPED = true;
            public const bool IMMUNE_PRONE_EXPLOSION_KNOCKBACK_WHILE_SHIELD_EQUIPPED = true;
            public const int SHIELD_WALL_TEMP_WOUNDS_CAP_PER_ROUND = 3; // limited temp wounds
            public const int HOLD_THE_BULKHEAD_TEMP_WOUNDS_CAP = 2; // per round
            public const int PHALANX_DISCIPLINE_BULKHEAD_STACKS = 3; // stacks → Concussive Shield-Bash
            // Eogun-inspired passive: While shield-equipped, the Breacher's adjacent
            // allies gain +2 deflection, representing the shield-wall posture.
            public const bool SHIELD_WALL_ADJACENT_ALLY_DEFLECTION = true;
            // Eogun-inspired passive: Phalanx Discipline - each Bulkhead stack (up to 3)
            // grants +5% damage reduction, culminating in a Concussive Shield-Bash at 3 stacks
            // that stuns the attacker for 1 round.
            public const int PHALANX_DISCIPLINE_DAMAGE_REDUCTION_PER_STACK = 5; // per stack %
            public const int PHALANX_DISCIPLINE_CONCUSSIVE_STUN_ROUNDS = 1; // stun duration
            // Eogun-inspired passive: Hold the Bulkhead - when the Breacher would take
            // damage while shield-equipped, convert 50% of that damage to temporary wounds
            // (capped at the per-round limit), representing the shield absorbing impact.
            public const bool HOLD_THE_BULKHEAD_CONVERT_DAMAGE = true;
            public const int HOLD_THE_BULKHEAD_CONVERT_PERCENT = 50; // 50% conversion
        }

        //====================================================================
        // Officer-inspired talent trees (modeled after Eogun's Officer modifications)
        //====================================================================

        /// <summary>
        /// Fireblade Balance Gauge Passives - Eogun-inspired talent suite.
        /// These passives interact with the Fury/Patience gauge, providing tactical
        /// choices each round beyond the active abilities.
        /// </summary>
        public class RTFFirebladeGaugePassives
        {
            // Eogun-inspired: at the start of each round, if the gauge is on the Fury side,
            // the Fireblade gains +5% movement speed until the end of the round.
            public const bool FURY_MOVEMENT_SPEED_BONUS = true;
            // Eogun-inspired: at the start of each round, if the gauge is on the Patience side,
            // the Fireblade gains +5% accuracy on overwatch/reactions until the end of the round.
            public const bool PATIENCE_REACTION_ACCURACY = true;
            // Eogun-inspired: gauge decay is slower out of combat - encounters start
            // at neutral state unless a talent preserves state.
            public const bool OUT_OF_COMBAT_SLOW_DECAY = true;
            // Eogun-inspired: once per encounter, the Fireblade can force the gauge
            // to neutral at the start of the first round as a free action.
            public const bool FORCE_NEUTRAL_START = true;
        }

        /// <summary>
        /// Kommando Balance Gauge Passives - Eogun-inspired talent suite.
        /// These passives interact with the Kunnin'/Brutal gauge, providing tactical
        /// choices each round beyond the active abilities.
        /// </summary>
        public class RTFKommandoGaugePassives
        {
            // Eogun-inspired: at the start of each round, if the gauge is on the Kunnin' side,
            // the Kommando gains +2 dodge until the end of the round.
            public const bool KUNNIN_DODGE_BONUS = true;
            // Eogun-inspired: at the start of each round, if the gauge is on the Brutal side,
            // the Kommando gains +5% melee damage until the end of the round.
            public const bool BRUTAL_MELEE_DAMAGE = true;
            // Eogun-inspired: gauge decay is faster if the Kommando takes damage,
            /// representing the ebb and flow of combat momentum.
            public const bool DAMAGE_TRIGGED_DECAY = true;
            // Eogun-inspired: once per encounter, the Kommando can force the gauge
            // to neutral at the start of the first round as a free action.
            public const bool FORCE_NEUTRAL_START = true;
        }

        /// <summary>
        /// Officer Archetype Talent Package - Eogun-style expanded talent suite.
        /// These talents are inspired by Eogun's extensive modifications to the Officer
        /// archetype, providing a full suite of active abilities, passives, and upgrade paths.
        /// </summary>
        public static class OfficerInspiredTalents
        {
            // Eogun-inspired: Voice of Command - boosts ally characteristics by 10+3×FEL
            // for 1 round, all other abilities can be applied regardless of distance,
            /// 1-round cooldown, cannot target same ally for 2 rounds.
            public const int VOICE_OF_COMMAND_CHARACTERISTIC_BASE = 10;
            public const int VOICE_OF_COMMAND_FEL_MULTIPLIER = 3;
            public const int VOICE_OF_COMMAND_DURATION_ROUNDS = 1;
            public const int VOICE_OF_COMMAND_COOLDOWN_ROUNDS = 1;
            public const bool VOICE_OF_COMMAND_CANNOT_RETARGET = true; // 2 rounds

            // Eogun-inspired: Bring It Down! - grants ally extra turn with 3 AP
            // (up from 2), if under Voice of Command and kills enemy gains 3×FEL momentum,
            /// 1-round cooldown, cannot use on same ally more than once per round.
            public const int BRING_IT_DOWN_AP = 3;
            public const int BRING_IT_DOWN_MOMENTUM_MULT = 3;
            public const int BRING_IT_DOWN_COOLDOWN_ROUNDS = 1;
            public const bool BRING_IT_DOWN_CANNOT_RETARGET = true;

            // Eogun-inspired: Get Back in the Fight! - removes burning, bleeding,
            // toxin, stunned; if under Voice of Command grants 3×WP temp wounds.
            public const int GET_BACK_IN_FIGHT_REMOVES_STATUS = 1;
            public const int GET_BACK_IN_FIGHT_TEMP_WOUNDS_MULT = 3;

            // Eogun-inspired: Move, Move, Move! - grants 1.5×FEL movement points,
            // range increased to 6 tiles from 4.
            public const int MOVE_MOVE_MOVE_MP_MULT = 1; // 1.5× represented as scaling
            public const int MOVE_MOVE_MOVE_RANGE_TILES = 6;

            // Eogun-inspired: Take Aim! - effective attack distance 3×, minimum damage
            // 40+4×FEL%, range increased to 10 cells from 8.
            public const int TAKE_AIM_EFFECTIVE_DISTANCE_MULT = 3;
            public const int TAKE_AIM_MIN_DAMAGE_BASE = 40;
            public const int TAKE_AIM_FEL_MULTIPLIER = 4;
            public const int TAKE_AIM_RANGE_TILES = 10;

            // Eogun-inspired: Finest Hour! - heroic act granting ally extra turn with
            // full AP and MP, no attack limit. Upgrades: +3×FEL% damage, Voice of Command
            // effect, +3×FEL temp wounds, -1 AP cost for non-attacking abilities.
            public const bool FINEST_HOUR_GRANT_EXTRA_TURN = true;
            public const int FINEST_HOUR_DAMAGE_MULT_FEL = 3;
            public const bool FINEST_HOUR_GRANT_VOICE_OF_COMMAND = true;
            public const int FINEST_HOUR_TEMP_WOUNDS_MULT_FEL = 3;
            public const bool FINEST_HOUR_REDUCE_AP_COST = true;
        }

        //====================================================================
        // Background talent packages (expanded shared power budget)
        //====================================================================

        /// <summary>
        /// Shared power budget for tabletop backgrounds - EXPANDED.
        /// Every background should grant a comparable package:
        /// 2-3 skill proficiencies, 1 thematic talent/feature, 1 gear/contact hook.
        /// Minor Scion gets social/economic access offset by obligations/rivals/investigation hooks.
        /// Eogun-inspired: expanded budget to include passive talent options and
        /// scaling benefits that match the depth of Eogun's Officer talent suite.
        /// </summary>
        public class RTFBackgroundTalentBudget
        {
            public const int SKILL_PROFICIENCIES = 2; // 2-3 skill proficiencies
            public const int THEMATIC_TALENTS = 1; // 1 thematic talent/feature
            public const int GEAR_CONTACT_HOOKS = 1; // 1 gear/contact hook

            /// <summary>Minor Scion offset: social/economic access with obligations.</summary>
            public const int MINOR_SION_SOCIAL_ACCESS = 1;
            public const int MINOR_SION_OBLIGATIONS = 1; // rivals, investigation hooks
            public const bool MINOR_SION_BETTER_THAN_BEST_IN_SLOT = false; // must not be strictly better

            // Eogun-inspired: additional skill/ talent budget for deeper customization.
            public const int ADDITIONAL_SKILL_PROFICIENCY = 1;
            public const int ADDITIONAL_THEMATIC_TALENT = 1;
            // Eogun-inspired: Minor Scion social/economic suite - represents the depth
            /// of Eogun's own background talent design with obligations and rivals.
            public const int MINOR_SION_SOCIAL_SUITE = 3; // social skills, contact, obligation hooks
        }
    }
}