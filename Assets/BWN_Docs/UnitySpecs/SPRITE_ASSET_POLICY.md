# Sprite Asset Policy

Last updated: 2026-05-25

## Purpose

This document defines the working sprite production policy for SD combat units.

The goal is to make GPT-generated sprite sheets easier to slice, align, animate, and reuse in Unity.

## Seoha Current Test Asset

Current Seoha prototype sheets are sniper-based.

Current quality status:

```text
Prototype only.
Do not treat the current Seoha Transparent folder as final production art.
```

Reason:

- The current `Transparent/` Seoha sheets do not fully match each other in sprite style, face rendering, brightness, and color tone.
- `idle`, `walk`, `hit`, and `die` appear to come from a different visual batch than `attack`, `s1`, `s2`, and `ultimate`.
- The current white-background removal pass can damage bright face pixels, eye highlights, and pale skin areas.
- The current sheets are acceptable for combat timing and Unity pipeline tests, but they should not be used as the final visual standard for Seoha, Irin, or Soa.

Source sheets:

```text
Assets/Art/Characters/Seoha/SpritePrototype/seoha_idle_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_walk_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_attack_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_hit_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_die_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_skill_s1_precision_snipe_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_skill_s2_linear_pierce_4f.png
Assets/Art/Characters/Seoha/SpritePrototype/seoha_skill_ult_white_night_aimline_4f.png
```

Transparent runtime copies:

```text
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/
```

Measured Seoha prototype size:

```text
1774 x 887 px
4 horizontal frames
Approx frame size: 443.5 x 887 px
Current Seoha PPU: 462
Current Seoha world height at scale 1: 887 / 462 = 1.92 units
```

The half-pixel frame width is not ideal for mass production, but it is accepted for the current prototype because the existing Seoha/Irin/Soa pipeline already supports auto-detected frame width and PPU calibration.

Current required Unity step after new Seoha sheets are added:

```text
BWN > Prototype > Setup Character - Seoha
```

## Why AI Sprite Sheets Jitter
AI usually redraws each frame independently. Even when a prompt says "same position", feet and body center often move by a few pixels.

Example:

```text
Frame 1 foot: (60, 110)
Frame 2 foot: (63, 108)
Frame 3 foot: (59, 112)
```

A 2 to 4 px difference is enough to make the animation visibly shake in Unity.

Therefore, AI output must be treated as source art. Game-ready sprites need anchor alignment and consistent canvas cleanup after generation.

## Two-Stage Standard

Use two different standards:

1. **AI generation master** - larger canvas for better art quality.
2. **Unity runtime sprite** - smaller fixed canvas for animation and mobile use.

### AI Generation Master

Use this standard when asking GPT/image tools to generate source art:

```text
Sheet size: 2048 x 1024 px
Frame count: 4 horizontal frames
Frame size: 512 x 1024 px
View: 3/4 front view unless otherwise specified
Background: flat #00ff00 chroma-key or transparent PNG
Character anchor: feet fixed to the same pixel position in every frame
Foot anchor target: x = 256 within each frame, y = 930 to 970 depending character height
```

Why:

- 2048 width gives enough detail for generated source art.
- 512 px frame width is easy to slice.
- 1024 px height leaves room for hair, coat, boots, and action poses.
- A fixed foot anchor prevents animation jitter.

### Frame Count Policy

The old prototype assumed `4 horizontal frames` for every state. This remains acceptable for quick tests, but it is not yet locked for production.

Open candidate for the next Seoha test:

| State | Suggested Frames | Master Sheet If 512 x 1024 Per Frame | Runtime Sheet If 192 x 192 Per Frame |
|---|---:|---:|---:|
| Idle | 4 | 2048 x 1024 | 768 x 192 |
| Walk | 6 | 3072 x 1024 | 1152 x 192 |
| Attack | 5 | 2560 x 1024 | 960 x 192 |
| Hit | 3 or 4 | 1536/2048 x 1024 | 576/768 x 192 |
| Die | 5 or 6 | 2560/3072 x 1024 | 960/1152 x 192 |
| Skill | 5 or 6 | 2560/3072 x 1024 | 960/1152 x 192 |

Guideline:

- Frame count may vary by animation state.
- Frame size must stay fixed within one production standard.
- Foot baseline, center X, character scale, and world height must remain consistent across all states.
- Effects must still be separate assets, regardless of frame count.

This is an open production question to revisit before generating the next Seoha replacement set.

### Chroma-Key Background Rule

A green chroma-key background is acceptable for AI sprite generation, but it must be perfectly flat.

Use:

```text
flat solid #00ff00 chroma-key background
```

Do not allow:

```text
ground shadow
floor ellipse
drop shadow
ambient shadow
green gradient
background texture
lighting variation in the background
```

Why:

- A pure flat green background is easy to remove during post-processing.
- Shadows and gradients create semi-green edge pixels that are harder to clean.
- Ground ellipses can be mistaken for intentional art and may leave dirty pixels around the boots.

If the generated sheet includes a shadow under the feet, treat it as a source draft, not a game-ready sprite sheet. Regenerate or remove the shadow before Unity import.

### White Background Removal Warning

The current white-background removal workflow is not production-safe for pale anime character sprites.

Observed issue:

```text
Assets/Art/Characters/Seoha/SpritePrototype/Transparent/
```

The existing `Remove White Bg` tool removes or fades pixels based on high brightness. This can incorrectly affect:

- pale skin
- face highlights
- eye whites
- hair highlights
- light anti-aliased edge pixels around the face

Result:

- The face can look broken, dirty, too dark, or partially erased after background removal.
- Style and color differences become harder to judge because damaged alpha changes perceived brightness.

Policy:

- Do not use white-background removal as the final pipeline for operator sprites.
- Prefer transparent PNG output or perfectly flat `#00ff00` chroma-key source art.
- If white-background source art is used for drafting, approve the character art before cleanup, then use manual cleanup or a safer mask-based process.
- A future cleanup tool should remove only the exact chroma-key range, not generic bright pixels.

### Unity Runtime Sprite Standard

After cleanup/alignment, export runtime sheets at one of these sizes:

| Use | Frame Size | 4-Frame Sheet | Notes |
|---|---:|---:|---|
| Small enemy | 128 x 128 | 512 x 128 | Slimes, weak mobs |
| Normal operator | 192 x 192 | 768 x 192 | Seoha and normal agents |
| Large boss | 256 x 256 | 1024 x 256 | Boss / elite enemy |

Current recommendation:

```text
Normal character frame: 192 x 192 px
4-frame sheet: 768 x 192 px
Foot baseline: y = 165 px
Center X: x = 96 px
Bottom margin: 27 px
Unity pivot: x = 0.5, y = 0.14
```

All animation states for one unit must use the same runtime frame size.

Important:

- The current Seoha prototype uses a high-resolution runtime import path: 887 px frame height at PPU 462.
- The `192 x 192` rule is the recommended normalized export policy for future mass production, not an immediate requirement for the current prototype sheets.
- Before converting Seoha to 192 x 192, compare readability against the current PPU 462 setup in `SpriteCombatPrototype`.
- If 192 x 192 loses too much character detail, keep a higher runtime frame size while preserving the same world height target of 1.92 units.

World-size rule:

```text
Normal operator target height: 1.92 world units
Camera OrthoSize: 5.5
Screen height ratio target: 12% to 18%
Current validated ratio: 17.4%
```

## Character Scale Rule For Master Frames

Within each 512 x 1024 frame:

- Character should be full body.
- Boots must be visible.
- Hands must be visible unless the pose intentionally hides them.
- Leave at least 40 px top margin above hair.
- Leave 40 to 70 px bottom margin below boots.
- Keep the foot position consistent across all frames.
- Keep the head size and body scale consistent across all frames and states.

## Costume Text And Number Policy

Do not bake readable character IDs, names, unit numbers, faction numbers, or rank text into combat sprites.

Reason:

- Operator numbers are not final yet.
- Names, numbers, factions, and ranks may change during balancing and story development.
- Text baked into sprites is expensive to correct across idle, walk, attack, hit, die, and future skin variants.
- Small sprite text is usually unreadable in combat and often becomes visual noise.

Allowed:

```text
blank ID card holder
blank badge shape
generic shoulder patch shape
simple non-readable emblem
plain radio / tactical device
```

Not allowed:

```text
No.07
SEOHA
readable name tag
readable ID badge text
readable number patch
rank text
faction text
serial number
```

If character identity must be shown, use UI portraits, HUD labels, or data-driven Unity text outside the sprite sheet.

## Baked Effect Policy

Do not bake combat effects into character animation sheets.

Reason:

- Effects need separate timing control in Unity.
- Effects are reused across operators and enemies.
- Baked effects make hit timing, sorting order, scale, and color tuning harder.
- Baked muzzle flashes, hit sparks, smoke, and particles can interfere with background removal.

Character animation sheets should contain character body motion only.

Not allowed in character sheets:

```text
muzzle flash
bullet trail
shell casing
hit spark
impact mark
damage slash
magic glow
smoke
explosion
particle effect
aura
shock mark
comic impact symbol
```

Allowed:

```text
weapon raised
weapon recoil pose
body flinch
hair and coat motion from impact
collapsed pose
```

Create effects as separate assets instead:

```text
pistol_muzzle_flash_4f.png
hit_spark_4f.png
slash_hit_4f.png
deploy_ring.png
range_circle.png
```

## Runtime Anchor Rule

Within each 192 x 192 runtime frame:

- Character must be horizontally centered.
- Foot center should land on x = 96.
- Foot baseline should land on y = 165.
- Leave floor margin below feet for shadow/effects.
- Keep the same foot baseline for idle, walk, attack, hit, die, and skill.
- If a death frame lies on the ground, keep the body within the same 192 x 192 canvas and preserve the logical pivot.

Pivot formula:

```text
Pivot Y = bottom_margin_px / frame_height
Example: 27 / 192 = 0.140625
```

Unity custom pivot for 192 x 192:

```text
X: 0.5
Y: 0.14
```

For fast prototype use, `Bottom Center` can work, but custom pivot is preferred once sprites are aligned.

## State Sheets

Create one sheet per animation state:

```text
character_idle_4f.png
character_walk_4f.png
character_attack_4f.png
character_hit_4f.png
character_die_4f.png
character_skill_4f.png
```

For production, replace `_4f` with the actual approved frame count when a state uses 5 or 6 frames:

```text
character_walk_6f.png
character_attack_5f.png
character_die_6f.png
```

Do not combine multiple states into one giant sheet during generation. State-specific sheets maintain better consistency.

## Prompt Template

Use this base template for GPT sprite generation:

```text
Create a game-ready SD chibi combat sprite sheet for <CHARACTER_NAME>.

Use the provided character reference for identity, hairstyle, outfit, color palette, and mood.

Canvas and layout:
- 2048 x 1024 image.
- 4 horizontal frames.
- Each frame is exactly 512 x 1024 px.
- Full body visible in every frame.
- Same character scale in every frame.
- Feet anchored to the same pixel position in every frame, at bottom center of each 512 px frame.
- Character centered horizontally in each frame.
- Standing on an invisible ground line.
- Equal spacing, no overlap between frames.

Character:
<CHARACTER_IDENTITY_AND_OUTFIT>

Sprite style:
- 2.5 to 3-head SD proportions.
- Dark anime mobile RPG style.
- Clean readable silhouette.
- Not too cute, not childish.
- 3/4 front view.
- Game sprite style, flat readable lighting.

Animation:
<STATE_SPECIFIC_FRAME_DESCRIPTION>

Background:
- Perfectly flat solid #00ff00 chroma-key background.
- No shadows, gradients, texture, floor plane, or lighting variation in the background.

Constraints:
- Keep character design consistent across all frames.
- Keep face, hair, outfit, proportions, view angle, and scale consistent.
- No text, no watermark, no UI, no extra characters.
- Do not include readable name tags, unit numbers, ID badge text, rank text, or faction text on the costume.
- Blank ID card holders and generic non-readable patches are allowed.
- Do not include baked combat effects such as muzzle flash, bullet trails, shell casings, hit sparks, impact marks, smoke, glow, aura, or particles.
- Do not crop the body.
- No dynamic camera angle, no motion blur, no dramatic perspective.
```

If an AI generator keeps adding a ground shadow, append this correction:

```text
Keep the exact same character, style, outfit, face, and pose quality.
Regenerate with a perfectly flat solid #00ff00 background only.
No ground shadow, no floor ellipse, no drop shadow, no ambient shadow, no gradient, no texture.
Character pixels only on the green background.
Keep the feet on the same invisible baseline in every frame.
```

Avoid these words in normal sprite prompts unless intentionally needed:

```text
dynamic pose
dramatic angle
motion blur
cinematic perspective
extreme action
```

These often cause anchor drift, inconsistent scale, and hard-to-clean silhouettes.

## Seoha Identity Block

Use this block for Seoha prompts:

```text
Seoha is a cold, quiet female tactical agent with short black bob hair, uneven bangs, pale skin, sharp gray eyes, and a calm distant expression. She wears a black tactical long coat, white shirt, black tie, black vest, black gloves, black tactical pants, black combat boots, black belt, chest radio, blank ID card holder, and generic shoulder patch with no readable text or numbers. Her mood is restrained, serious, and professional.
```

## State Prompt Blocks

### Idle

```text
Frame 1: neutral standing pose.
Frame 2: slight breathing motion, shoulders rise a little, coat hem moves slightly.
Frame 3: subtle blink or half-blink, hair and coat sway gently.
Frame 4: shoulders return down, coat hem and hair settle.
Feet remain planted at the exact same pixel position in every frame.
```

### Walk

```text
Create a clear 4-frame walk cycle.
Frame 1: left foot forward.
Frame 2: passing pose.
Frame 3: right foot forward.
Frame 4: passing pose.
Coat hem and hair sway with the steps. Arms move subtly, tactical and restrained.
Keep the body centered and the feet anchored to a consistent ground line.
```

### Attack

```text
Create a non-looping 4-frame tactical sniper rifle attack.
Frame 1: ready stance.
Frame 2: quick forward aiming motion, coat begins to flare.
Frame 3: firing pose with clear weapon recoil, no muzzle flash.
Frame 4: recovery pose returning toward neutral.
Attack should be serious, controlled, and readable on mobile.
```

### Hit

```text
Create a non-looping 4-frame hit reaction.
Frame 1: neutral guard.
Frame 2: small impact flinch.
Frame 3: brief recoil with hair and coat motion.
Frame 4: recovery stance.
No blood, no gore, no exaggerated comedy pose.
```

### Die

```text
Create a non-looping 4-frame defeat animation.
Frame 1: hit reaction, body flinches backward.
Frame 2: losing balance, knees bending, coat falling with motion.
Frame 3: collapsed to one knee or falling sideways.
Frame 4: lying or kneeling defeated, eyes closed.
No blood, no gore, no broken limbs.
```

## Required Post-Processing

AI-generated sheets are not considered game-ready until these steps are complete:

1. Choose a reference frame, usually idle frame 1.
2. Record the foot anchor pixel position.
3. Align every other frame to the same foot anchor.
4. Crop or pad every frame to the same canvas size.
5. Remove chroma-key background.
6. Export runtime frame size, usually 192 x 192 for operators.
7. Import into Unity with the correct custom pivot.
8. Check animation in Play Mode for jitter.

## Unity Import Policy

Default import settings:

```text
Texture Type: Sprite (2D and UI)
Sprite Mode: Multiple
Slice: Grid by Cell Size
Normal operator slice: 192 x 192
Small enemy slice: 128 x 128
Large boss slice: 256 x 256
Pivot: Custom
Normal operator pivot: X 0.5, Y 0.14
Pixels Per Unit: 100
Filter Mode: Bilinear for painted SD art, Point for pixel-art output
Compression: None while prototyping
Mip Maps: Off
Alpha Is Transparency: On after chroma-key removal
```

If chroma-key is not removed yet, keep source files separate from cleaned transparent PNGs.

Recommended folder split:

```text
SourceWithGreen/
Transparent/
UnityClips/
```

## Current Open Question

Before producing many characters, confirm the final frame standard by testing:

1. Generate at 2048 x 1024 / 512 x 1024 source size.
2. Post-process Seoha to 768 x 192 / 192 x 192 runtime size.
3. Import with custom pivot X 0.5, Y 0.14.
4. Check jitter against Claude's current auto-foot-pivot workaround.
5. Confirm mobile camera readability.

Additional open questions for the next review:

1. Decide whether normal operators should stay 4-frame-only or move to state-based 4/5/6-frame sheets.
2. Decide whether the next Seoha set should use `attack/s1/s2/ultimate` as the style reference or regenerate all states from a new approved reference.
3. Replace or retire the current white-background removal workflow before approving new final Transparent sheets.
4. Consider whether a future Spine-like part-based animation pipeline is desirable after the frame-by-frame prototype is validated.

## New Character Checklist

For each new character:

```text
[ ] Decide runtime frame size: 128, 192, or 256.
[ ] Decide foot baseline pixel value.
[ ] Generate reference idle frame.
[ ] Verify in-game scale.
[ ] Generate remaining states.
[ ] Align frames by foot anchor.
[ ] Export same canvas size for every state.
[ ] Set Unity custom pivot.
[ ] Check animation clip in Play Mode.
```

