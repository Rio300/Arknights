# Sprite Animation Prompts

Last updated: 2026-05-25

## Purpose

Use this document when generating SD combat sprite sheets with GPT or another image generator.

This is the working prompt set for normal playable operators. Replace the character block and file/state name for Seoha, Irin, Soa, or future characters.

Important:

- The background cleanup pipeline is under review.
- The fixed 4-frame standard is under review.
- Do not treat this document as final production approval until the next sprite pipeline decision is made.

## Production Rule

Current production rule is under review.

Previous preferred generation pipeline:

```text
Generate on a plain white background.
Prioritize character quality, consistent face, outfit, scale, and readable silhouette.
Remove the background later during post-processing.
```

This is no longer approved as a final production pipeline.

Reason:

- White-background removal can damage pale skin, face highlights, eye whites, hair highlights, and bright anti-aliased pixels.
- Seoha `Transparent/` output shows visible face degradation after white-background cleanup.
- Style and color review becomes unreliable when alpha cleanup changes perceived brightness.

Temporary rule:

```text
Use white background only for rough drafting if it gives better character quality.
Do not approve white-background cleanup output as final without source-vs-transparent QA.
For final production tests, prefer transparent PNG output or perfectly flat #00ff00 chroma-key background.
```

Original reason white background was tested:

- GPT may corrupt green chroma-key backgrounds with noise, glow, gradients, or black areas.
- White background generation has produced cleaner character art.
- Background removal can be handled after the sprite quality is approved.

Current open question:

```text
Before generating the next Seoha replacement set, decide whether final production should use:
1. transparent PNG source,
2. flat #00ff00 chroma-key source,
3. white background source with manual/mask cleanup only.
```

## Shared Base Prompt

Copy this full block for every state, then append one of the animation state blocks below.

```text
Create a game-ready SD chibi combat sprite sheet for <CHARACTER_NAME>.

Use the provided character reference for identity, face, hairstyle, outfit, color palette, and mood.
Keep the same character design as the reference.

Canvas and layout:
- 2048 x 1024 image.
- 4 horizontal frames.
- Each frame is exactly 512 x 1024 px.
- Full body visible in every frame.
- Same character scale in every frame.
- Same camera angle in every frame.
- 3/4 front view.
- Character centered horizontally in each frame.
- Feet aligned to the same invisible ground baseline in every frame.
- Equal spacing between frames.
- No overlap between frames.
- Do not crop the body, boots, hands, hair, coat, or weapon.

If a 5-frame or 6-frame state is approved, keep the same 512 x 1024 px frame size and increase only the sheet width.

Character:
<CHARACTER_IDENTITY_AND_OUTFIT>

Sprite style:
- 2.5 to 3-head SD chibi proportions.
- Dark anime mobile RPG style.
- Clean readable silhouette.
- Polished hand-drawn game sprite.
- Sharp face and outfit details.
- Not too cute, not childish.
- Flat readable lighting.
- Consistent line weight.

Background:
- Prefer transparent PNG or perfectly flat solid #00ff00 chroma-key background for final production tests.
- Plain flat white background is allowed only for rough drafting and must be reviewed before cleanup.
- No black background.
- No floor shadow.
- No drop shadow.
- No cast shadow.
- No ambient shadow.
- No floor ellipse.
- No glow.
- No aura.
- No particles.
- No texture.
- No gradient.
- No noise.
- Character only.

Consistency constraints:
- Keep the same face in every frame.
- Keep the same hairstyle in every frame.
- Keep the same outfit in every frame.
- Keep the same body proportions in every frame.
- Keep the same head size in every frame.
- Keep the same color palette in every frame.
- Keep the feet on the same invisible baseline in every frame.
- No extra characters.
- No UI.
- No readable text on the costume.
- No readable name tag.
- No readable ID badge text.
- No unit number.
- No rank text.
- No faction text.
- No serial number.
- Blank ID card holders and generic non-readable patch shapes are allowed.
- No baked combat effects.
- No muzzle flash.
- No bullet trail.
- No shell casing.
- No hit spark.
- No impact mark.
- No damage slash.
- No magic glow.
- No smoke.
- No explosion.
- No aura.
- No comic impact symbol.
- No watermark.
- No motion blur.
- No dramatic perspective.
- No cinematic camera angle.
```

## Character Block Template

Use this format for each character.

```text
<CHARACTER_NAME> is <short personality and role>.
Key face traits: <eyes, expression, face impression>.
Hair: <hair color, style, bangs, length>.
Outfit: <main clothing, armor, coat, uniform, accessories>.
Weapon or combat role: <weapon / magic / support tool>.
Mood: <tone keywords>.
```

## Seoha Character Block

```text
Seoha is a cold, quiet female tactical agent.
Key face traits: pale skin, sharp gray eyes, calm distant expression, restrained serious mood.
Hair: short black bob hair with uneven bangs and a clean rounded silhouette.
Outfit: black tactical long coat, white shirt, black tie, black vest, black gloves, black tactical pants, black combat boots, black belt, chest radio, blank ID card holder, generic shoulder patch with no readable text or numbers.
Weapon or combat role: tactical sniper rifle user, precise ranged attacker.
Mood: professional, quiet, controlled, dark tactical.
```

## Idle Prompt

Filename:

```text
<character>_idle_4f.png
```

Append this animation block to the shared base prompt:

```text
Animation: idle loop.

Frame 1: neutral standing pose, calm and ready.
Frame 2: subtle breathing motion, shoulders rise slightly, coat hem moves a little.
Frame 3: subtle blink or half-blink, hair and coat sway gently.
Frame 4: return to neutral standing pose, shoulders settle.

The movement should be very subtle and loop cleanly.
Feet remain planted at the exact same invisible ground baseline in every frame.
```

## Walk Prompt

Filename:

```text
<character>_walk_4f.png
```

If the 6-frame standard is approved, use:

```text
<character>_walk_6f.png
```

Append this animation block to the shared base prompt:

```text
Animation: walk loop.

Frame 1: left foot forward, body slightly shifted forward.
Frame 2: passing pose, feet crossing the center rhythm.
Frame 3: right foot forward, body slightly shifted forward.
Frame 4: passing pose returning toward frame 1.

The walk should be tactical, restrained, and readable on mobile.
Coat hem and hair sway with the steps.
Arms move subtly according to the character's weapon and role.
Keep the character centered in each frame.
Keep the foot baseline consistent in every frame.
```

## Attack Prompt

Filename:

```text
<character>_attack_4f.png
```

If the 5-frame standard is approved, use:

```text
<character>_attack_5f.png
```

Append this animation block to the shared base prompt:

```text
Animation: non-looping attack.

Frame 1: ready stance, preparing to attack.
Frame 2: quick controlled attack motion, upper body shifts slightly forward.
Frame 3: clear attack pose with weapon recoil or body follow-through, but no visual effect.
Frame 4: recovery pose returning toward neutral.

The attack must be serious, controlled, and readable on mobile.
Do not use an extreme pose.
Do not rotate the camera.
Do not change the character scale.
Keep feet on the same invisible baseline as much as the action allows.
Do not include muzzle flash, bullet trail, shell casing, hit spark, smoke, glow, slash effect, or impact effect. Effects will be added separately in Unity.
```

For Seoha specifically, use:

```text
Attack detail for Seoha:
Tactical sniper rifle attack.
Frame 2: raises the sniper rifle into a controlled shoulder aim.
Frame 3: firing pose with clear sniper rifle recoil, no muzzle flash.
Frame 4: controlled recovery stance.
No shell casing.
No bullet trail.
No smoke.
No hit spark.
```

## Hit Prompt

Filename:

```text
<character>_hit_4f.png
```

Append this animation block to the shared base prompt:

```text
Animation: non-looping hit reaction.

Frame 1: neutral guard or idle-adjacent stance.
Frame 2: small impact flinch, shoulders tense.
Frame 3: brief recoil, hair and coat react to the impact.
Frame 4: recovery stance returning toward neutral.

No blood.
No gore.
No broken limbs.
No comedy exaggeration.
No extreme knockback.
No hit spark.
No impact mark.
No comic impact symbol.
Keep the character readable and close to the original standing position.
Keep the foot baseline consistent.
```

## Die Prompt

Filename:

```text
<character>_die_4f.png
```

If the 5-frame or 6-frame standard is approved, use:

```text
<character>_die_5f.png
<character>_die_6f.png
```

Append this animation block to the shared base prompt:

```text
Animation: non-looping defeat.

Frame 1: hit reaction, body flinches and loses balance.
Frame 2: knees bending, character begins to collapse.
Frame 3: collapsed to one knee or falling sideways, coat follows the motion.
Frame 4: defeated pose, lying down or kneeling with eyes closed.

No blood.
No gore.
No broken limbs.
No disturbing injury detail.
Keep the full body inside each frame.
Keep the defeated pose within the same 512 x 1024 frame.
Preserve the logical foot/pivot area even when the character is collapsed.
```

## Skill Prompt

Filename:

```text
<character>_skill_4f.png
```

If the 5-frame or 6-frame standard is approved, use:

```text
<character>_skill_5f.png
<character>_skill_6f.png
```

Append this animation block to the shared base prompt:

```text
Animation: non-looping special skill.

Frame 1: skill ready stance, focused and composed.
Frame 2: activation motion, weapon or tool pose changes, no glow.
Frame 3: main skill body pose, no visual effect.
Frame 4: recovery pose returning toward combat stance.

The skill should be stronger than the normal attack but still readable on mobile.
Use character motion only.
No full-screen effect.
No huge explosion.
No excessive particles.
No glow.
No aura.
No magic circle.
No projectile.
No impact effect.
No dramatic camera angle.
Keep character scale, face, outfit, and view angle consistent.
```

## One-Shot Request Template

Use this when asking GPT to generate the next sheet:

```text
Use the attached approved <CHARACTER_NAME> sprite sheet as the visual reference.
Keep the same face, hairstyle, outfit, proportions, line quality, color palette, and SD chibi style.

Now create <character>_<state>_4f.png using the Sprite Animation Prompts rules:
- 2048 x 1024 canvas.
- 4 horizontal frames.
- 512 x 1024 px per frame.
- Full body visible.
- 3/4 front view.
- Same scale and camera angle in every frame.
- Feet aligned to the same invisible ground baseline.
- Transparent PNG or perfectly flat #00ff00 chroma-key background preferred for final production tests.
- Plain flat white background only if this is a rough draft and source-vs-transparent cleanup QA will be done.
- No shadow, no gradient, no texture, no noise.
- No baked combat effects.
- Effects will be created separately in Unity.

Animation state:
<PASTE_STATE_BLOCK_HERE>
```

## Approval Checklist

Approve a generated sheet only if:

```text
[ ] 4 frames are clearly separated horizontally.
[ ] Character identity matches the reference.
[ ] Face quality is not degraded.
[ ] Outfit details remain consistent.
[ ] Feet roughly align to the same baseline.
[ ] No body parts are cropped.
[ ] Background is clean enough for removal.
[ ] No unwanted shadow, aura, particles, baked combat effects, or noisy artifacts.
[ ] Motion reads correctly for the requested state.
```

If the state uses 5 or 6 frames, replace the first checklist item with:

```text
[ ] The approved frame count is clearly separated horizontally.
[ ] Every frame is exactly the same size.
```

Cleanup QA checklist:

```text
[ ] Source and transparent output were compared side by side.
[ ] Face, eyes, skin highlights, and hair highlights are not erased or faded.
[ ] The transparent output does not look darker, dirtier, or more broken than the source.
[ ] Cleanup did not create white halos, gray halos, or semi-transparent holes.
```

