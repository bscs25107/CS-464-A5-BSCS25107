# CS464 Assignment 05 · RUHMA BINTE ASAD · BSCS25107
**Video (90–180 s):** [Google Drive link](https://drive.google.com/file/d/1xJOBs_rFPLmIw74k17GfS3TRx7LPI04v/view?usp=sharing)

##### Level 1
<p>
<img src="Docs/1.png" width="320" alt="Level 1 in its own light">

##### Level 2

<img src="Docs/2.png" width="320" alt="Level 1 in its own light">

##### Level 3
<img src="Docs/3.png" width="320" alt="Level 1 in its own light">

##### Level 4
<img src="Docs/4.png" width="320" alt="Level 4 in its own light">

##### Level 5
<img src="Docs/5.png" width="320" alt="Level 4 in its own light">

##### Before
<img src="Docs/b1.png" width="240" alt="FrameStats on the HUD of a build">
<img src="Docs/b.png" width="240" alt="FrameStats on the HUD of a build">

##### After
<img src="Docs/a.png" width="240" alt="FrameStats on the HUD of a build">
</p>

## The lights
| Level | Mood | Sun · intensity | Ambient | Fog · density | Lamps · range | Lamp mode | Why |
|---|---|---|---|---|---|---|---|
| Menu | a room with the lights on | #FFFFFF · 0.60 | #4A5568 | none | — | — | A plain main screen is visible |
| Level 1 | Morning | #FFE9C8 · 1.10 | #6E86A8 | #9AA9BE · 0.000 | some m | Baked | Brightest level along with a warm low suna nd no fog so the air is clear. The lamp never moves, so Baked costs nothing at runtime. |
| Level  2 | Late Afternoon | #FFC178 · 0.95 | #5A6B8C | #C0B49E · 0.004 | some m | Baked | Orange sun for late light and light dusty fog to add depth.|
| Level 3 | night, by the fire | #4A5A78 · 0.28 | #232C44 | #0E131C · 0.010 | 1 · 9 m | Baked/Mixed | Dimmest sun , so only the fire lamp lights the goal. Dark blue ambient keeps the shadows from going black. |
| Level 4 | ice cavern | #BFE6FF · 0.55 | #3E5C78 | #16324A · 0.020 | 1 · 7 m | realtime | Cold cyan sun and a blue fog make the cavern feel closed and cold.|
| Level 5 | the storm | #C8CFDC · 0.50 | #55606E | #9AA5B4 · 0.030 | 1 · 12 m | realtime | Flat grey light and the thickest fog  hide the far side, so the player sees only what is near. The lighted up pickups guide the way. |

## The door
| | Value | Why |
|---|---|---|
| **Clips · swing** | Door_Open, Door_Close · 0.6 s · 92° | 0.6s allow the door to open without blocking the player and  92° allows so the]at door clears the frame. |
| **The curve** | An ease with a small overshoot (68.7° at 0.15 s,  96.9° at 0.38 s, settles at 92°) | Most of the swing happens at the start of the curve, then it eases in and overshoots from 96 to 92, so it feels like a heavy door|
| **Close delay · range** | 0.5 s · 9 m | 0.5 s is long enough to allow player to see that it is a door and 9 m is the disstance where it could open the best|
| **Blend · exit time** | 0.08 s · only at a clip's end | A short blend hides the changing of states from one to other |
| **Animation Events** | Door_Open 0.02 s (door-open )and Door_Close 0.58 s (door-shut) | The latch plays as the door lets go and the sound as it meets the frame, so the sound belongs to the clip |

## The pickup
| Spin · bob | Phase across a row | Pooled | Why |
|---|---|---|---|
| **90° a second · 0.12 m at 1.5 bobs a second** | bobPhase 0, 1, 2 and so on | [pooled, 12 prewarmed, - ] | Spin uses deg/s so it is one turn every 4 s at any frame rate. Also,  sine reverses by itself, and a phase keeps the row out of step. |

## The frame, in a development build

| Reading | Before | After | Cause |
|---|---|---|---|
| Average frame | 94.5 ms | 33.3 ms |  At first every frame was slow such that 38 live pickups each had a Point Light with realtime shadows. |
| Worst frame | 100.4 ms | 36.4 ms |  At first the pickup spawner called instantiate() and destroy() about 20 times/sec, on top of the shadow cost. Now the worst frame is  |
| Batches | 679 | 628 | Static props marked Batching Static, one material per prop family |
| GC Allocated In Frame | 2552 B in a gameplay frame | 0 B | At first Instantiate/Destroy of pickups. and now the pickup pool, made at start and moved after. |

## Answers
1. **Which mode my sun and one lamp use, and what that costs me:** 
= Brightest sun ÷ dimmest sun
= 1.10 ÷ 0.28
= 3.9 : 1.
Every level has one Realtime Directional sun and at most 3or more lights with realtime/baked shadows. Light Probes are in every other level that has a Baked or Mixed lamp, so the player and the door are lit by the baked light.

2. **What my Animator Controller's parameter does, and why the swing is not in the script:**
The controller has one bool, Open. It guides the animator controller move between Closed, Opening, Open and Closing. The swing, ease and overshoot live in the clips, so we can tune them in the animation window without rewriting the script again and again  and  the script only decides when the door opens or closes.

3. **What allocated in my Update, and what the fix was:**
My pickup spawner called instantiate and destroy about 20 times a second, which allocated 2552 B in a gameplay frame.
*Fix*: I replaced it with a pool: PickupStress prewarms 48 pickups at Start, Rent pops one off a free stack and Return switches it off. Nothing is destroyed, so nothing is collected, and the frame now allocates 0B .


5. **My worst frame before the fix: what it was, what caused it, what it became:**
My worst frame was 100.4 ms against a 16.7 ms budget, and the average was 94.5 ms. Every frame was slow because each pickup had a realtime-shadow Point Light, and the spawner added garbage from Instantiate and Destroy. I removed the lights and added the pool, and the worst frame became 33.3.

6. **What I cut, and why (Part D):** Left out a camera shake on the door thud.
*Why*: It would add a script and one more thing to tune. The Animation Event sound already marks the thud, so the player reads the moment without it.

## Credits
| Sound or track| Who made it | Link | Licence |
|:---|:---|:---|:---|
|13819 star twinkle ding | Robinhood76 |[Link](https://freesound.org/people/Robinhood76/sounds/819418/) | 13819 star twinkle ding by Robinhood76 -- https://freesound.org/s/819418/ -- License: Attribution NonCommercial 4.0|
| Echoing Wind Chimes over a Deep Low-Frequency Ambient Drone| bassimat | [Link](https://freesound.org/people/bassimat/sounds/867568/)| Echoing Wind Chimes over a Deep Low-Frequency Ambient Drone by bassimat -- https://freesound.org/s/867568/ -- License: Creative Commons 0|
|Jingle_Win_01.wav|LittleRobotSoundFactory| [Link](https://freesound.org/people/LittleRobotSoundFactory/sounds/270545/)|Jingle_Win_01.wav by LittleRobotSoundFactory -- https://freesound.org/s/270545/ -- License: Attribution 4.0|
|8-Bit Lose Life|Qvantor|[Link](https://freesound.org/people/Qvantor/sounds/878326/)|8-Bit Lose Life by Qvantor -- https://freesound.org/s/878326/ -- License: Creative Commons 0|
|Ambient Soundscape with Shimmer.flac|NickR2020|[Link](https://freesound.org/people/NickR2020/sounds/520598/)|Ambient Soundscape with Shimmer.flac by NickR2020 -- https://freesound.org/s/520598/ -- License: Attribution 3.0|
|slap_|Firecat_the_potato_YT|[Link](https://freesound.org/people/Firecat_the_potato_YT/sounds/551309/)|slap_ by Firecat_the_potato_YT -- https://freesound.org/s/551309/ -- License: Creative Commons 0|
| Sparkle Burst |Qvantor | [Link](https://freesound.org/people/Qvantor/sounds/880771/)|Sparkle Burst by Qvantor -- https://freesound.org/s/880771/ -- License: Creative Commons 0 |
| Car Door Shut |adamdavidsmith | [Link](https://freesound.org/people/adamdavidsmith/sounds/877135/)|Car Door Shut by adamdavidsmith -- https://freesound.org/s/877135/ -- License: Creative Commons 0|
| open treasure sound |METKIR | [Link](https://freesound.org/people/METKIR/sounds/629534/)|open treasure sound by METKIR -- https://freesound.org/s/629534/ -- License: Attribution 4.0|
