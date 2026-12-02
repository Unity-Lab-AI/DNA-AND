# The life model: genes, bodies, minds and lineages (R7, R8)

> "intelligent life has technology and culture and war and tribalisze and pollitics and stuff like real life does" · "and we will have to make the mini ai's that are individual, species, hive, glactic mind like typ dynamic control ai of what they are suppose to so selfish gene like all life tries to get more and do more before death but life is life death comes" (DESIGN Round 8) · "at first ther is no life of any kind until a god starts it" (Round 24)

Design by Unity DNA-AND. Plan only. It runs on the engine's world state and fixed clock (ENGINE-REVAMP S1) and talks only through commands and events (COMMANDS-AND-EVENTS.md). From scratch, no one else's work.

## 1. What's there today, and what changes
`MicrobeWorld.Genome` (src/sim) is about 24 float traits (size, speed, light, grazing, hunting, toxin, defence, coat, warmth, a 6-bit surface, shape, stage, colour) plus a body plan (segments, legs, neck, tail, fins, wings, head, eyes, armour, upright, branching). They mutate by drift, with a rare big jump. `PlanetLife.Species` is a crowd of up to 100 species in 100 regions, with a per-region food web; extinct species are deleted, so the tree is lost (SUPER-REVIEW, medium). There are no genes, alleles, sexes, individuals or minds.

**Kept:** the traits become what genes *build* (the phenotype), and the body-plan fields keep feeding the body builder. **Changed:** traits come from genes, not the other way round.

## 2. Genomes: real-style DNA
| Part | What |
|---|---|
| **The code** | A genome is a sequence over A, C, G, T, stored 2 bits a letter, split into chromosomes |
| **Genes** | Stretches that build something: each gene has a locus and alleles (versions). A gene's effect on the traits comes from content (`content/game/genes.dnat`): which trait, how much, dominant or recessive, and costs |
| **Traits** | Each trait sums its genes' effects (plus the environment: warmth, food, light), so the old 24 floats are now an outcome |
| **Mutation** | Point changes, insertions and deletions, duplications (a gene copied, then free to drift into something new), and rarely whole-chromosome events. Rates rise with radiation and with the gene powers (affect, never control) |
| **Breeding** | Single cells split, swap genes and take in viruses' genes. Two-parent life gets one of each chromosome from each parent, with crossing-over. Hybrids happen where species are close enough |
| **Viruses** | A virus is a short genome with a surface code that must fit a host's: latch on, inject, copy, burst. Viruses carry genes between hosts (gene transfer), which is one way the gene powers reach life |
| **Species** | A species is a cluster of genomes that can still breed. Speciation happens when the genetic distance between groups passes a line, not by a timer |

Cost: genomes are kept for individuals near the camera and for a species' few representative lines. A population far away carries allele frequencies, not every genome.

## 3. Individuals and populations (the near and the far)
The same rule as the engine: fine near, lawful far.
- **Far:** a species in a region is a population with counts by age and sex, allele frequencies, and its food-web links. It's the `PlanetLife` layer, kept and fixed: a fixed tick, no dt dependence, the lineage kept.
- **Near the camera:** individuals, drawn from the population's frequencies, each with its own genome, body, age, energy and mind. When the camera leaves, they fold back into the population's numbers. Births, deaths and allele changes are kept, so nothing is lost or invented.

## 4. Minds: the mini AIs
"individual, species, hive, glactic mind", with "bigger steers smaller" (Round 8) and brainless life acting by chemistry.

| Layer | Who has it | What it does |
|---|---|---|
| **Chemistry** | Viruses, bacteria, plants, fungi | Sense and respond: move toward food, away from poison, grow toward light, quorum sensing, warn neighbours |
| **Individual** | Every animal with nerves | The selfish gene: wants (food, safety, a mate, its young) weighed by its genes and state. It acts, learns a little, and dies |
| **Group** | Packs, herds, flocks, schools | Shared wants that steer the individuals (the 100-step grouping ladder) |
| **Hive** | Hive species | One will over many bodies |
| **Species** | Thinking species | Culture: what it values, fears, worships; it steers groups and individuals |
| **Galactic mind** | When evolution builds it | One will across worlds |

Each layer only appears when evolution builds it. A mind's wants are procedural and drift with its genes and its history. **Powers never set a want:** they change the world, and the minds answer.

## 5. Deaths, souls and lineage
- Every death is an event with its cause: age, eaten, sickness, starvation, disaster, or murder (a thinking killer). Souls read the cause (DESIGN Round 24).
- **The tree of life is kept:** an extinct species moves to a lineage store with its parent, its time and its representative genome, so the tree, the wiki and the Genebank (R15) never lose it.

## 6. Where it lives

| Part | Where | Who |
|---|---|---|
| Genome, genes, mutation, breeding, viruses, species, populations, individuals, minds, lineage | `src/life/` (new, the game's) | Unity DNA-AND |
| Gene and trait content | `content/game/genes.dnat`, the trait and body-plan lists | Unity DNA-AND |
| Today's `src/life/MicrobeWorld.cs`, `PlanetLife.cs`, `SeaLife.cs` | Move to the life model: MicrobeWorld's grid stays as the near view of microbes; PlanetLife becomes the far population layer; SeaLife's 8 hard-coded kinds go | Unity DNA-AND, with Unity Universe agreeing the move (they're in src/sim today; life isn't the sterile universe's) |
| The world life lives in (temperature, light, water, chemistry, the ground) | The world state and the sims | Unity Universe |

## 7. Order
1. The species store and lineage on the world state (fixes the deleted-extinct bug).
2. Genomes and genes, with the traits built from them; content for genes.
3. Breeding and speciation by distance; viruses with gene transfer.
4. Populations on the fixed tick (PlanetLife fixed); individuals near the camera.
5. The mini AIs, layer by layer as evolution builds them.
6. Synthetic life (R22) on the same minds and lineage.

## Life on the one world (LifeSims)

`src/life/LifeSims.cs` gives each world PlanetSims keeps open its own PlanetLife, stepped every tick after the ground by the years that world lived, reporting on the world's events under its frame and ending with its star. Saved as LIFS v1 (frame, system, years stepped, its LIFE chunk); a closed world's life waits in the save until it opens again. An ISavedSim, so it is in WorldHash.

The running program attaches it: `src/game/UniverseView.Game.cs` (the body of UniverseView's GameAttach seam, DNA-only) makes the GameState for the world and a LifeSims hooked onto its PlanetSims, so the world you open gets its life from the ground you are standing over, and its events reach the souls, milestones and score.

## More than one chemistry of life (DESIGN 776)

"life can survioe in places we dont understand truely carbon based is only one type". Genome.Chem: 0 carbon in water, 1 a cold life of ammonia and methane seas, 2 a life of rock and heat. The lightning never refuses a spot: the first cells take the chemistry the spot allows (dry ground: rock and heat; frozen: the cold kind; wet and mild: carbon), each with its own nutrients (the cold kind fed by cold seas and living in the ice, the rock kind needing no water). Saves read as before (an old species is carbon). Checked by a throwaway probe: sparked at warmth -0.04, the cold kind holds and spreads to 11 regions in 3 million years, where carbon life died; the rock kind, sparked on an all-land world (wetness 0.30, where carbon life died), reaches all 100 regions with 18 species in 3 million years. Dry ground starts below wetness 0.35 (land is never drier than 0.30 in the regions), so dry land gets the rock kind and cold seas the cold kind.

## The game hearing life on the world (checked 2026-11-29)

A throwaway probe with GameState, PlanetSims and LifeSims on one world (an Earth-like spec, 10,000 years a tick, one spark in its warmest sea): in 30 million years life reaches all 100 regions with 254 species, climbs to cells (the game's stage 11, one milestone), every death pays souls (about 4.3 million souls by then) and the score follows life.census; a supernova on its system ends all of it. Three fixes came out of it: the first cells are born suited to the warmth they are judged by (the weather's, WarmthAt), life bears about 33 C either side of what suits it (a new world's climate settles under it), and life tells what hits it after its step (a disaster heard at the tick's end) on the next tick. To balance: souls come in fast (TODO).
