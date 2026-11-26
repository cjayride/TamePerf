# TamePerf

Keeps large ranches from melting FPS. Does **not** replace IdleBeasts or PUP FPS.

Install on **client and dedicated server**. Creature AI is owned by whoever loaded the zone.

## What it does

- **Cheap census:** breeding no longer walks every loaded AI (with `GetComponent`) once per animal. One shared snapshot, same ranges and caps.
- **Idle rest:** tamed, not hungry, not following, not ridden, not alerted animals think about once a second when every player is farther than `WakeDistance`. Default: only within 24 m of a **FeedingTrough** (name contains `trough` or `feed`). Farther than `FarDistance`, they tick every 0.25 s even without a trough.
- **Idle SFX:** vanilla idle creature sounds skip when nobody is nearby. Tamed horses (OdinHorse / name contains `horse`) stay quiet unless a player is within wake distance.
- **IdleBeasts:** if `anwo.IdleBeasts` is loaded, AI rest is left to IdleBeasts. Census and sound rules still run. Do not also install Husbandry’s idle throttle.

PUP FPS is a building baker. This mod is animals. They do not overlap.

## Uninstall

Safe to remove. No world data.
