# Objects: which route

Read this before making any 3D object. There are three ways to make one and one way to place them. Picking the wrong route is the most common reason an object comes out as a lump, costs an hour of GPU, or sits alone on a bare table.

## The three ways to make an object

| Route | For | Why | Playbook |
| --- | --- | --- | --- |
| **Smalls kit** | Things you could hold in one hand: ketchup bottle, plate, mug, napkin dispenser, ashtray, book, beer bottle, phone, keys | Too small for the generator to get right, and there will be hundreds on screen. Built by hand from simple shapes, many to one shared texture, so a whole room of them costs almost nothing to draw | `smalls.md` |
| **Generated prop** | Things with too much shape to box out, between a toaster and a car: jukebox, coffee machine, cash register, armchair, hydrant, dumpster | The four-view generator is good at irregular, organic or fiddly shapes | `prop.md` |
| **Hand-built furniture** | Boxy, straight-edged pieces: tables, counters, shelves, cabinets, booths | The generator crumples flat panels into lumps. These are quicker and better built from boxes and profiles | `Tools/Town/props/furniture.py` (playbook to come) |

Buildings, fences, poles and shelters are not objects in this sense. They are built by the town generator in code.

**How to choose in ten seconds**

1. Could you hold it in one hand? **Smalls kit.**
2. Is it mostly flat panels and right angles? **Hand-built furniture.**
3. Otherwise: **generated prop.**
4. Unsure between two routes: take the cheaper one (smalls, then furniture, then generated), make it, and look.

## The one way to place objects

Making objects does not make a room look used. A diner table with one perfect ketchup bottle in the exact centre is still dead. Placing is its own job, with its own playbook: **`set-dressing.md`**.

The order is always:

1. Pegs for the place (real photos of real diner tables, real bar backs, real kitchen counters).
2. List what is on the surfaces in the pegs. That list is the order for the smalls kit and the prop jobs.
3. Make the objects.
4. Dress the place from the pegs.

Never make objects first and then look for somewhere to put them.

## Budgets for all routes

The 2008 look sets these. An object over budget is returned even if it looks good.

| Size of thing | Triangles | Texture |
| --- | --- | --- |
| Hand-sized (smalls) | 12 to 150 each | A share of one 512 px sheet per kit |
| Up to a person's size | 300 to 1,000 | 256 px |
| Bigger than a person | 1,000 to 2,500 | 256 or 512 px |
| Vehicles | 1,500 to 3,000 | 512 px |

No normal maps or shine on objects. Flat, matte, a little grimy.
