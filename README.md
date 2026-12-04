# CS464 Assignment 05 · RUHMA BINTE ASAD · BSCS25107
**Video (90–180 s):** [Google Drive link](...)

<p>
<img src="Docs/level-1.png" width="320" alt="Level 1 in its own light">
<img src="Docs/level-4.png" width="320" alt="Level 4 in its own light">
<img src="Docs/build-framestats.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights
| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | A plain main screen is visible |
| Level 1 | Morning | #FFE9C8 · 1.10 | #6E86A8 | #9AA9BE · 0.000 | some m | Baked | Brightest level along with a warm low suna nd no fog so the air is clear. The lamp never moves, so Baked costs nothing at runtime. |
| Level  2 | Late Afternoon | #FFC178 · 0.95 | #5A6B8C | #C0B49E · 0.004 | some m | Baked | Orange sun for late light and light dusty fog to add depth.|
| Level 3 | night, by the fire | #4A5A78 · 0.28 | #232C44 | #0E131C · 0.010 | 1 · 9 m | Baked/Mixed | Dimmest sun , so only the fire lamp lights the goal. Dark blue ambient keeps the shadows from going black. |
| Level 4 | ice cavern | #BFE6FF · 0.55 | #3E5C78 | #16324A · 0.020 | 1 · 7 m | [mode] | Cold cyan sun and a blue fog make the cavern feel closed and cold.|
| Level 5 | the storm | #C8CFDC · 0.50 | #55606E | #3A4048 · 0.030 | 1 · 12 m | [mode] | Flat grey light and the thickest fog  hide the far side, so the player sees only what is near. The lighted up pickups guide the way. |

## The door
| | Value | Why |
|---|---|---|
| Clips · swing | [Door_Open, Door_Close reversed] · [0.6 s] · [92°] | |
| The curve | [an ease with a small overshoot: 68.7° at 0.15 s, peak 96.9° at 0.38 s] | |
| Close delay · range | [1.5 s] · [3 m] | |
| Blend · exit time | [0.08 s] · [at a clip's end only] | |
| Animation Events | [Door_Open 0.02 s door-open] · [Door_Close 0.58 s door-shut] | |
## The pickup
| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| [90° a second] · [0.12 m at 1.5 bobs a second] | [bobPhase 0, 1.1, 2.2 … (radians)] | [pooled, 12 prewarmed] | [why] |
## The frame, in a development build
| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | [ms] | [ms] | |
| Worst frame | [ms] | [ms] | [what made it] |
| Batches | [146] | [14] | [batching, shared materials] |
| GC Allocated In Frame | [B in a gameplay frame] | [0 B] | [the pool] |
## Answers
1. **Which mode my sun and one lamp use, and what that costs me:** 
= Brightest sun ÷ dimmest sun
= 1.10 ÷ 0.28
= 3.9 : 1.
Every level has one Realtime Directional sun and at most 3or more lights with realtime/baked shadows. Light Probes are in every other level that has a Baked or Mixed lamp, so the player and the door are lit by the baked light.

3. **What my Animator Controller's parameter does, and why the swing is not in the script:** [answer]
4. **What allocated in my Update, and what the fix was:** [answer]
5. **My worst frame before the fix: what it was, what caused it, what it became:** [answer]
6. **What I cut, and why (Part D):** [one piece of polish left out on purpose, not one of Parts A–C, and the reason.]
## Credits
- [Sound or track] · [who made it] · [link] · [licence]
