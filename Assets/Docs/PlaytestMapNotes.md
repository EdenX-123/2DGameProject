# Playtest And Map Notes

## Must Fix Before Boss

- Checkpoint should feel like progress, not only a fall reset. Death and fall now both return to the latest checkpoint, so place checkpoints before a new route section or after a meaningful challenge.
- Keep a safe space around every checkpoint. The player should not respawn inside enemy attack range or next to a pit edge.
- Test each slime encounter with the faster attack cooldown. If two slimes overlap, the player may get pressured too hard before the boss system exists.
- Use the Slime Attack Dummy prefab in a separate test area, not inside the main path, so it does not confuse normal level flow.

## Can Optimize

- The tutorial should explain healing where the player learns attack/energy. It now shows `C - HEAL AT 5 ENERGY` near the attack prompt.
- Checkpoint text should explain its new role. It now tells the player that touching it saves progress and restores HP.
- The timer should not pressure the player while they are reading tutorial text. Start it when leaving the tutorial and entering the main level.
- Split MainGame into four readable sections: tutorial, basic combat, platform route, final challenge.
- Put one core idea in each section. For example: one slime fight, then one jump route, then one parry practice encounter.
- Add small rewards after hard moments, such as a checkpoint, a quiet platform, or a short decoration area.
- Make fall recovery short. If the player misses a jump, the checkpoint should return them near the jump, not far before it.

## Verified In Build

- Full energy does not heal at full HP, so energy is not wasted.
- Parry works in live combat.
- Checkpoints work as respawn/progress points.
- Attacking and pausing do not leave buffered gameplay input after unpause.

## Before Boss Battle

- Reserve a flat arena after the final checkpoint. Keep it wider than normal combat platforms so the player can read attacks.
- Teach one boss idea earlier with a slime or dummy: repeated attacks, parry timing, or spacing.
- Make sure the player reaches the boss with full health from the final checkpoint.
- Do not add boss damage numbers until the parry, energy, and checkpoint flow feel stable.

## Simple Map Pattern

1. Safe start with movement.
2. First slime with low punishment.
3. Checkpoint and heal.
4. Platform section with one fall risk.
5. Checkpoint and heal.
6. Parry/dummy-style combat lesson.
7. Final checkpoint.
8. Boss arena placeholder.
