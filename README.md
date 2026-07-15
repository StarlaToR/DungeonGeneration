
**Version** : Unity 6000.0.5f1
**Author :** Bruno Gomes, Antoine Mordant, Bryan Bachelet 
**Languages :** C#

## Introduction
---
The goal of the project was to work on different subjects related to procedural generation. We decide to set our work in the context of the dungeon crawler. So we work on the dungeon generation and loot tables subjects. 

## How to launch project
---

## Dungeon Generation
--- 
For the dungeon generation we based our work on the TinyKeep Algorithm method.
This method is segmented in multiple steps.
<br>
<ul>
<li> <h3> 1) The cell creation. </h3>
	At first, we generate the <b>cells (squares of random sizes) </b> that will be the base of our dungeon. They are <b>placed randomly</b> in a limited spawn zone, overlaping each other. The randomization is based on a <b>pre-determined seed</b>.

	We use a seed to generate a huge amount of cells of random size, placed randomly in a determined zone, overlapping each other with different size depending on multiple parameters.
<li> <h3> 2) The cell separation </h3>
	In order to separate the overlaping cells, we use a simple <b>2D avoidance steering algorithm</b>. We move the cells the less possible to keep the smallest distance between them.

	We will split all the cells in order to not have any cells overlaping, we aim for the lowest distance between cells to keep them close, but no cell should overlap another.
<li> <h3> 3) The grid </h3>
	For the next steps, we <b>fit the cells in a grid</b> for an easier use. We <b>round</b> the position of the cells to fit the grid.

	We create a grid to have a clear view of the cells position, the grid is as small as possible to be as precise as it can be.
<li> <h3> 4) The room selection </h3>
	Now that our cells are placed in the world and in the grid, we iterate through them and store their id if the cell size is bigger than a threshold. These cells are now considered as rooms, the main pieces of the dungeon.
<li> <h3> 5) The Delaunay algorithm </h3>
	Now for the selection of the rooms and the creation of the dungeon we need to select all the rooms and create links between them so we can add paths. In order to do that we use the Delaunay Algorithm with the Bowyer-Watson implementation to link all the rooms together. 
<li> <h3> 6) The Minimum spanning tree </h3>
	Now that all the rooms are linked we choose to get a single path that allows to go from every room to any other one without passing through the same room twice, so no loop.
	<br> 
	For that we use the MST implementation that will find this tree and then we can delete all the paths from the Delaunay that are not in the MST. <br>
	To still have some variety in the dungeon we need some loop so in order to keep some, we decide that when a path from the Delaunay is deleted we choose a radom value and if it is lower than an arbitrary value the path won't be deleted. <br>
	This way we keep some loops randomly among the dungeon.
<li> <h3> 7) Path creation </h3>
	Now to create the actual path between the rooms, we will try to re-use as much cells as possible (the smaller cells that didn't match the condition to be a room). <br>
	Using the MST links, we use the grid to create our paths. We trace a segment between the rooms and every cell that is on the segment or around it (at a determined width) is now part of the path. If the segment or its surroundings find an empty space in the grid, we create a small cell to fit in it and join it to the path.

	So we take all the cells overlapping a path and we decide to keep them, then for the space between them and where this a path and no cells we instantiate new small cell. 
<li> <h3> 8) Cleaning </h3>
	At this point we have the dungeon technically finished. <br>
	But we need to clean it, we still have a lot of cells unused so we destroy them all.
<li> <h3> 9) Walls </h3>
	The final part is to detect all the edges of all the rooms and path by using the mesh vertices, and from those we create walls to allow the dungeon to become playable and stop the player from falling of the edge.
</ul>

## Loot Tables
---
For the loot tables, the first concern was to have an equal rate for each possibility. To answer that, we implemented an algorithm to generate numbers with low discrepancy. The algorithm was the Sobel algorithm. We combine this algorithm with another one to shuffle numbers and create our own random API. 

For the table, we implement a simple system with a scriptable object. The table has a few features :
- Tables work with enums with a specific attribute
- Tables can have conditional conditions to adapt them to the context of use.

## Improvements Areas
---
Even though we are proud of our project, there are still a lot of improvements possible. Let's list the main one :
- Add Asset 
	- Adding asset to see if our algorithm is flexible enough to be used professionally
- Create architectural variation for the biome
- Having a specific window for table editing
- Generate the dungeon in 3D
- Reduce the generation time



### Bibliography
---
**Dungeon Generation :**
- [Article Tiny Keep algorithm ]( https://www.gamedeveloper.com/programming/procedural-dungeon-generation-algorithm)

**Low Discrepancy :**
- [Article Low Discrepancy for drop table ]( https://blog.demofox.org/2020/03/01/using-low-discrepancy-sequences-blue-noise-in-loot-drop-tables-for-games/)
- [When Random Numbers Are Too Random: Low Discrepancy Sequences](https://blog.demofox.org/2017/05/29/when-random-numbers-are-too-random-low-discrepancy-sequences/)

**Shuffle Algorthim :**
* [Fast & Lightweight Random “Shuffle” Functionality – FIXED!](https://blog.demofox.org/2013/07/06/fast-lightweight-random-shuffle-functionality-fixed/)
* [Fast & Lightweight Random “Shuffle” Functionality](https://blog.demofox.org/2013/06/08/fast-lightweight-random-shuffle-functionality/ "Fast & Lightweight Random “Shuffle” Functionality")
* [Murmur Hash 2](https://en.wikipedia.org/wiki/MurmurHash)