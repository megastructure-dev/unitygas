

# Unity GAS (Gameplay Ability System)

## What this package is

GAS is a data-driven framework for defining character abilities, gameplay effects, entity attributes, and other gameplay/combat logic. It provides a few key concepts that simplify implementation of potentially-complex MOBA- and RPG-style gameplay abilities:

- an Ability defines something that an entity can do
  
  - usually involves applying one or more GameplayEffects to either the owner or a target

- an Attribute is a named float value than an entity possesses

- a GameplayEffect defines how one or more Attributes changes over time

This system enables straightforward implementation of simple abilities (e.g. dealing instant damage to a single target, or instantly healing the player by some flat amount) as well as much more complex abilities. With some custom code, you can use GAS to implement multi-frame and even multi-stage abilities, like a charging blast which deals more damage or affects a larger area based on how long the player holds the ability key/button.

## What this package is NOT

- The **REAL** GameplayAbilitySystem from Unreal Engine. Unreal's system includes a huge number of features and capabilities which are not present in this port - most notably, replication/prediction and general multiplayer support. This package is intended for single-player games only; if you feel up for the challenge, feel free to fork and work on adding some sort of multiplayer/networking support.

- A "no-code" solution. In order to implement abilities of any complexity, you'll need to extend the `AbstractAbilityScriptableObject` class (and related classes) with custom logic. Once this logic is coded, most of the rest of the work takes place in-Editor, but you should expect to write some code before you can fully take advantage of GAS. The sample project provides examples of custom game logic that extends or interfaces with GAS.

*An additional clarification:* I have only tested this package in 2D games/projects at this point. While this code is not specifically, intentionally constrained to working *only* in 2D, I will make no guarantees regarding how well it handles 3D applications. 

## Installation

The package can be added from the git URL, cloned locally from git and imported from disk, or added to your assets via the Unity Asset Store (WIP).

## Dependencies

GAS depends on the free and open-source GameplayTags package, found here : https://github.com/megastructure-dev/gameplaytags

## Core concepts and usage

WIP

## Sample scene overview

The included sample illustrates the fundamentals of GAS; in order to keep things as simple as possible, there are no visual components beyond IMGUI text and buttons. Here are a few aspects of the sample and what they demonstrate:

- Stat (Attribute) initialization
  
  - `InitPlayerStatsAbility` applies instant GEs, which set the `BaseValue` of each Attribute; this is a common convention for initializing a GAS entity with non-0 Attributes

- Heal ability
  
  - basically the simplest type of ability - includes a Cost GE (which lowers `Mana` by 20), a Cooldown GE (with a period equal to the desired cooldown in seconds), and a simple healing GE which instantly adds some amount to `IncomingHealing`

- Time bomb ability
  
  - a more complex ability illustrating how to use AbilityTasks; includes a custom `TimerTask` subclass, which runs for a specified amount of time before completing
  
  - ability definition shows how to initialize, run, and respond to AbilityTasks
  
  - applies a GE on ability activation to deal a small amount of damage, then applies a status GameplayTag and runs a `TimerTask` for 2 seconds - after time is elapsed, remove the status Tag and apply a second GE to deal a larger amount of damage

- Poison (damage-over-time) GameplayEffect
  
  - a straightforward GE with a duration of a few seconds and a periodic tick of 1 second; each tick, a damage GE is applied, which adds a flat amount to `IncomingDamage` in order to achieve a damage-over-time effect
  
  - grants `State.Poisoned` GameplayTag, which allows other pieces of game code to easily see whether the host entity is posoned currently

- Shield (damage reduction) GameplayEffect
  
  - because this sample tracks `IncomingDamage` and `IncomingDamageMult` as standalone Attributes instead of modifying `Health` directly, this damage-reduction GE can simply reduce the value of `IncomingDamageMult` by `0.5` for a few seconds, and the player will take half damage; see note at the end of this heading for more info regarding this pattern
  
  - this durational GE also applies a GameplayTag with the value `State.Shielded`, which allows other pieces of game code to easily see whether the host entity is shielded currently

- Mana regeneration
  
  - when the player is initialized, an infinite, periodic GE is applied, which adds 2 to the `Mana` Attribute every tick; this results in constant background `Mana` regeneration

- Attribute event handlers
  
  - see note below regarding how to handle healing/damage via attribute event handlers rather than having GEs modify the `Health` Attribute directly
  
  - the included `ClampingHandler` class shows how to use separate `Max` Attributes (`Health` vs `MaxHealth`) in order to actually constrain the value of their corresponding Attribute; in the sample, `Health` and `Mana` never drop below 0 or exceed the values of `MaxHealth` and `MaxMana`, respectively

One more thing this sample shows is a slightly-more-advanced convention: the `IncomingHealing` and `IncomingDamage` Attributes (along with their corresponding multiplier Attributes). Instead of a damage GE subtracting straight from `Health`, it instead adds to `IncomingDamage`, and any frames in which this occurs will trigger an event handler which multiplies the `IncomingDamage` value with `IncomingDamageMult` and subtracts it from `Health`. The inverse occurs for `IncomingHealing` as well. This convention basically separates the "dealing damage" aspect of the interaction from the "decreasing health" aspect, and allows game logic or GEs an opportunity to transform a damage or healing instance. The sample's Shield ability shows this, as its GE reduces `IncomingDamageMult` by half, which effectively reduces all damage taken by half for the duration.

## Ability "recipes"

WIP

## Licensing and credit

This package is built upon code from the `unity-gameplay-ability-system` repository : https://github.com/sjai013/unity-gameplay-ability-system

See `THIRD_PARTY_NOTICES.md` for further licensing information.

## Further reading

https://github.com/tranek/GASDocumentation

While unofficial, this documentation of Unreal Engine 5's GameplayAbilitySystem is incredibly thorough and informative. Since this doc focuses on the "real" GAS, many of the specific details are not relevant to this Unity port. However, the high-level concepts and practices included in the writeup map pretty well to this package, so I'd still consider this to be a valuable resource.

For material that is more pertinent to this specific package (but less comprehensive), I have written a few devblog entries detailing exactly how several abilities are implemented in my game prototype using GAS. Articles include GIFs, screenshots, and code snippets; while some specifics may be out of date, the high-level info should still be useful. Here's a link : https://medium.com/@megastructurestudios
