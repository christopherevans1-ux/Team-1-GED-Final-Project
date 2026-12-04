GED Final Project Submission:
Roles:
Christopher: Game mechanics programmer (Object pooling enemy, dirty flag, achievement observer & state, improved Factory spawner)
Yushan: UI and game mechanics programmer (Object pooling VFX, improved audio manager, vfx observer and state)
Owen: Game level designer (level generator improvement, profiling, Enemy states)

# Game Design Pattern Improvements:
## Factory Enemy Spawner: 
Spawner now falls closer in-line to the factory pattern standard. It now can spawn both enemy types. This was done due to feedback that the spawner had the right idea, however it didn’t fully reflect the factory pattern we learnt in class.
<img src="./Screenshots/Factory_EnemyType.png" width="100">
<img src="./Screenshots/Factory_SpawnEnemy.png" width="100">



## Audio Manager: 
Used the Observer Pattern to significantly reduce calls to audio functions in Audio Manager. Meanwhile, fixed some bugs, such as when rebinding the jump function, the sound still played when pressing the space bar; played death sound consistently after the player died; when the player died and restarted, losing all sounds and VFX in the second round.
<p align="center">
  <img src="./Screenshots/AudioManager.png" width="100">
  <img src="./Screenshots/AudioManager_Subject.png" width="100">
</p>



##Level Generation
Level generation now generates on different y values, so that it can randomly jump up or down.
BeforeAfter
# Optimization Design Patterns:
## Dirty Flag:
### Pseudocode
In Enemy script
``` text
//—Initialization—
comparePOS <- (9,2)
checkedPOS <- false
//—Game Loop—
Function Update():
comparePOS <- this enemy position - player position
if(comparePOS x & y are -25 < x/y < 25) checkedPOS <- true
if(checkedPOS is true)
		Do enemy movement
```
### Explanation: 
Implemented by having a variable called comparePOS that takes the enemy position and subtracts it from the player. If the enemy is within range, it checks the checkedPOS bool to true, thus allowing the enemy to move around. This is to save space so that enemies that are far away from the player aren’t moving around and taking up space.
## Object Pooling (Spawner):
### Pseudocode
**BasicESpawner**
``` text
//—Initialization—
maxPoolSize <- 8
stackDefaultCapacity <- 8
Timer <- 0
ObjectPoolSpawnerLocation
basicPrefab

//—Game Loop—
Function IObjectPool():
	Get functions
		if(_pool doesn’t exist)
			_pool is new ObjectPool<enemy class>(
CreatedPooledItem, OnTakeFromPool, OnReturnedToPool, OnDestroyPoolObject, is true, stackDefaultCapacity, maxPoolSize)
		Return _pool
IObjectPool<enemy class> _pool
Function CreatedPooledItem():
	go <- Instantiate basic enemy at set location & rotation
	poolEnemy <- go(find enemy component)
	go name <- “poolEnemy”
	poolEnemy goes into pool
	Return poolEnemy
Function OnReturnedToPool(takes enemy):
	Set enemy gameobject to false
Function OnTakeFromPool(takes enemy):
	Set enemy gameobject to true
Function OnDestroyPoolObject(takes enemy):
	Destroy enemy
Function ObjectPoolSpawner():
	Get enemy from pool
	Enemy position <- ObjectPoolSpawnerLocation position
Function Update():
	Add time to timer
	if(timer is greater or equal to 2)
		ObjectPoolSpawner()
		Timer <- 0
```
**Enemy**
``` text
//—Initialization—
isPool <- true
IObjectPool<enemy class> pool {get set}

//—Game Loop—
Function OnCollisionEnter2D(collision)
if(enemy is dead)
	if(isPool <- true)
		ReturnToPool()
	Else
		Destroy Enemy
Function ReturnToPool():
	Release this object from pool
```
### Explanation: 
Implemented by creating a set of functions attached to the ObjectPool variable that are then built upon to carry out the different functions (spawn, remove, take, return).  It then runs these functions accordingly during events like when the pool requests an enemy that was not created, reuses an enemy, needs to delete one, and returns one. It then gets the enemy using Pool.Get(), and spawns it at the spawner location specified by the user. Then in the update it’ll call to summon the ObjectPoolSpawner function on a 2 second timer. This was implemented this way since it can limit how much memory the spawner uses compared to the original spawner, allowing for more enemies to exist while creating less garbage for the game to deal with.
## VFX Object Pooling:
### Flowchart:
	![Object Pooling](./Diagrams/VFX_ObjectPooling.svg)
### Explanation: 
The landing and enemy stomp effects generate many short-lived particles. Without optimization, these particles are repeatedly instantiated and destroyed, causing unnecessary CPU overhead and memory allocations.
	To address this problem, I implemented a dynamic object pool using a Stack. When a particle is requested, the pool reuses an inactive particle if one is available. Otherwise, it creates a new one. When a particle reaches the end of its lifetime, it is deactivated and returned to the Stack instead of being destroyed.
	This reduces repeated object creation, destruction, and managed memory allocations. The trade-off is that inactive particles remain in memory.


# Observer & State:
## Achievement System:
###Pseudocode, UML, or a flowchart:
**State/Subject**
``` text
//—Initialization—
Action playerIsDead;
Function deadAchievement():
Invoke PlayerIsDead if criteria is met
```
**Observer**
``` text
//—Initialization—
Subject  Player
loserAchievementText

Function playerDied():
	Activate loserAchievementText
Function Awake():
if(player exists in instance)
	Subscribe observer to player
Function OnDestroy():
if(player exists in instance)
	Unsubscribe observer from player
```
### Explanation: 
Implemented by having the subject check if the criteria is met to award the player their achievement. If it’s met, the observer observes that the subject’s criteria is met, and then proceeds to announce the achievement to the player. The observer also applies and removes itself from the player with the awake and destroy functions. This was implemented as a troll achievement. In a more built upon game, this could be used for many different achievements to provide players with extra challenges to complete or little kick out of the player. This benefits our project by allowing us to create more achievements in the future based upon this simple achievement system created for the player dying.

## VFX:
### Flowchart:
![Observer Pattern](./Diagrams/VFX_Observer.svg)
### Explanation: 
The Observer pattern is used to trigger visual effects when the player lands on the ground or stomps an enemy.
	Movement and Enemy notify the Subject when these gameplay events occur. The observer subscribes to the corresponding events and receives the position at which the visual effect should be played. It then calls the GameManager, which forwards the request to VFXEffects.
	This separates gameplay logic from visual effect implementation. Movement and Enemy do not need to know how particles are generated or managed. As a result, visual effects can be modified or extended without changing the core gameplay logic.

### Enemy States:
	pseudocode, UML, or a flowchart:
	Explanation: Basically just patrols between two points and then when the player enters the sight radius, it moves towards the player. It helps add some difficulty to the enemies as they are now an actual threat. 

# Performance Profiling:
## Unity Profiler:
### VFX Object Pooling:
General Comparison
<img src="./Screenshots/VFXPooling_Comparison.png" width="100">
Destroy Count Comparison
<img src="./Screenshots/VFXPooling_Comparison_DestroyCount.png" width="100">
Instantiate Count Comparison
<img src="./Screenshots/VFXPooling_Comparison_InstantiateCount.png" width="100">
OnCollisionEnter2D Count Comparison
<img src="./Screenshots/VFXPooling_Comparison_OnCollisionEnter2DCounts.png" width="100">
Hierarchy after one jump
<img src="./Screenshots/VFXPooling_Hierarchy.png" width="100">

## Plugin/Dll:
https://docs.unity3d.com/Packages/com.unity.project-auditor@3.2/manual/index.html 

Unity plugin that helps with game optimization by showing high memory usage, performance, and also gives build report insights.






### Acknowledgements of third-party assets:
ChatGPT was used for generating landing and stomp particle effect code.



GED Project Check-in:







# Team 1 GED Final Project

Group Formation:
To create our group. We focused on building our group based on the bonds we’ve formed from working on past projects together. This allows us to keep our team chemistry and allows us to always be on the same page when working out solutions for our project. We also chose our members due to each of us knowing how to program. This allows us to divide and conquer our code and communicate with each other about our progress, how to fit them together, and how we can further improve our game.

Roles:
Christopher: Game mechanics programmer (player, enemies, undo, spawner, singletons)
Yushan: UI and game mechanics programmer ( Custom Button mapping, Replay system)
Owen: Game level designer (Terrain/level and background generator + plugin integration)
Interactive Media Scenario Information:
The scenario that we will use is one of our own In-Class projects that we’ve been working on throughout the semester. The purpose of this scenario is to have the player make it from the start to the end of the level without dying. It’s also meant to display our game’s randomly generated background terrain and levels, along with the undo/redo feature (more of a rewind). The player is expected to complete the level as fast as they can while using the environment in front of them. The player can run, jump, undo/redo, kill enemies, and die from hazards(falling off the map, enemies). The scenario will also utilize the pause feature, an audio manager that will handle all sounds, custom button mapping in a UI menu, and the replay system, which will allow people to view their runs and see their performance.
Singleton:
Game Manager (used to manage level restart, enemy spawner and game states)
Pseudocode UML or Flowchart: 
// —initialization—
PlayerObject <-  player
GoalObject <- LevelGoal
EnemySpawner <- spawner
Timer <- 0
gamePaused <- false

//—GameLoop—
Function Update():
player = find player gameobject
Spawner = find spawner gameobject
Goal = find goal gameobject

Spawnloop()
deathRestart()
winSequence()
if(player presses escape key and game not paused)
PauseGame()
if(player presses escape key and game is paused)
ResumeGame()

Function deathRestart();
if(player presses R and player is dead)
	Reload game scene
	Player is not dead
Function SpawnLoop():
	Add time to timer
	if(timer is greater or equal to 3)
		Spawn enemy
		Reset timer
Function PauseGame():
	Game is paused
	Time scales by 0
Function ResumeGame():
	Game is unpaused
	Time scales by 1
Function winSequence():
	if(player has won)
		Display win screen

Explanation: Implemented grabbing the player, goal and other objects needed (like spawner) then updating triggers the function each frame to check to see if its requirements have been met. If so then that function proceeds as intended. Update functions are kept clean by having function logic inside their own space, making code more readable. Project benefits from this since enemies can spawn on the level providing a challenge for the player, restart allows the player to easily try again instead of reloading the game, pause implementation allows for players to take a breather, strategize or set away from the game for a few seconds, and the win sequence provides the player with a reward for completing the level.

Audio Manager (Manages when sounds are played)
Pseudocode UML or Flowchart: 
// ---Initialization---
PlayerObject <-  player
sound effect <- jumpSound
sound effect <- deathSound
sound effect <- winSound
sound effect <- enemyDeathSound
AudioSource <-audioSource

// ---GameLoop---
 function Update():
    player = find player gameobject
    audioSource = find object in scene with the same type as AudioSource
    if((player pressing spacebar & is not dead & is on ground & game is not paused):
      play jump sound effect
    if(player jumps on-top of an enemy):
      player jump sound and enemy death sound
    if(player is dead):
      play death sound effect
    if(player beat the level):
      play win sound effect

Explanation: Implemented by taking in all sound effects for the game and playing them when a specific requirement is met. This was implemented this way since all sound effects (or sound related components) could be stored in one area, allowing for easy debugging of sound effects and it keeps the project tidy since sound files aren’t scattered across multiple scripts with multiple listeners that could overlap and ruin the experience.

Undo Feature Manager(URCommandManager)
Pseudocode UML or Flowchart: 
//—Initialization—
Create undo Stack for positions

//—GameLoop—
AddAndExecuteCommand(undoCommand parameter):
	Push undoStack

Undo():
	if(undoStack count is greater than 0)
		Remove and return top of stack(pop)
		Activate command UndoMechanic()

Explanation: Implemented by creating a stack that stores past positions. When the player performs the Undo function their character will be teleported back to the position they were 2 seconds ago (Defined in the players core movement) This manager makes it easier for the undo command to run its stack variables in the background of the game until called upon and tidies up the code, allowing us to easily isolate any issues that may arise.
Command and Design Pattern:
Custom Button mapping
Pseudocode UML or Flowchart: 
//—Initialization—
Function Execute()
KeyBindings <- default keys for each action
Commands <- command objects for each action
Actions <- keys
//—GameLoop—
Function Update():
if(game is not paused and rebind menu is closed and player is alive):
	if(action key is held):
		commands[action].execute()
//—Button Mapping UI—
Function OpenMenu():
Display rebind menu
Pause game
Function StartRebinding(action)
selectedAction <- action
Display “Press a key”
Wait for player input
Function UpdateRebining():
if(waiting for new key):
  if(backspace is pressed):
	Canel rebining
if(new key is pressed):
  if(key is taken by another action):
	Display “key already used”
else
KeyBindings[selectedAction] <- newKey
Update button text
Finish rebinding

Function CloseMenu():
	Hide rebine menu
	Game continues
Explanation: Allows players to change the keyboard controls based on their preference. Implemented by using Command pattern to separate the player’s keyboard input from the game actions. When players press a key, the system finds the command assigned to that key and executes it. When it comes to changing key bindings, players can select the key they want to change and system waits for new key. It also checks if the selected key is being used. If the key is available, the new setting will be updated in the UI. This system makes the controls more flexible for players and keeps our input system more organized.

Undo Mechanic:
Pseudocode UML or Flowchart: 
Command Script:
	Undo Function
UndoMoveCommand Script:
	//—Initialization—
	targetTransform <- target
	Vector3 previousPosition
	Timer <- 0
	//—GameLoop—
	URMoveCommand(target, pastPlayerPos):
		target = parameterTarget
		Previous position = pastPlayerPos

	Undo(): if(previous position isn’t null)
Target position = previous position

Explanation: Implemented by first creating a basis for the function in the URCommand script. Then it's defined by the move command where the target is the player and the function gets fed a previous player position. Then when the Undo function is activated (called from the manager basically) it teleports the player back to their previous position. However if the player presses this button before a position can be recorded (within the first 2 seconds of the game start) it doesn’t proceed. This benefits the project by providing our game with its core mechanic. Giving players a 1 time second chance instead of falling to whatever demise was coming to them, allowing for them to complete their run. Finally the code was implemented this way in case we wished to build upon the undo system (better management or redo) as it’s isolated from other scripts and doesn’t pose that much of a challenge to change.

Replay system
Pseudocode UML or Flowchart: 
//—Initialization—
Playerobject <- player
Rigidbody2d <- player’s rigidbody2d
Positions <- empty list
Isreplaying <- false
Maxrames <- 3000
//—GameLoop—
Function FixedUpdate():
	if(game is not replaying and position count < maxframes ):
	  Add current player’s position to positions
//—Replay System—
Function ReplayFunction():
	if( game is not replaying and position count > 1 ):
	  Start ReplayCoroutine()
Function ReplayCoroutine():
	isReplaying <- true;
	Save current player position
	Save current player velocity
	Disable player movement script
	Disable player physics
	For each position in positions:
	  Move player to recorded position
	  Wait for next physics update
	Restore original position
	Restore original velocity
	Enable player physics
	Enable player movement script
	Isreplaying <- false
Explanation: Used FixedUpdate() to record the player’s position during each physics update, with a maximum of 3000 recorded positions. When the player clicks the replay button, the system starts a coroutine to replay the recorded movement. During the replay, the player’s movement and physics simulation are temporarily disabled. The system then moves the player through each saved position. After replay finishes, the player returns to their original position, and the movement and physics simulation are enabled. It only replays the player’s position not the whole run. This system allows the player to review their movement.

Factory Pattern:
Enemy Spawner system
Pseudocode UML or Flowchart: 
Abstract Enemy Spawner:
	Abstract Enemy spawner function
BasicESpawner:
	//—Initialization—
	PremadeEntity <-basicEnemyPrefab	
	
	//—GameLoop—
	Override EnemySpawner function():
		Spawn PremadeEntity at object position and rotation
		Return spawned enemy
Explanation: Implemented by periodically spawning an enemy from a certain position and rotation. The function starts at an abstract phase, allowing us to create copies of it for enemies (basicESpawner) then we can implement the spawner function into a game manager to either spawn enemies on a timer or when a criteria is met. This allows for the game to spawn enemies for us rather than we create them making our generated levels easier to manage.

Spawning items for scene environment
Pseudocode UML or Flowchart: 
//—Initialization—
Create ShapeList
  	Set ShapeList = [Circle, Square, Triangle]

Set NumberOfShapes = 100

Set MinX and MaxX for background width

Set MinY and MaxY for background height

//—GameLoop—
GenerateShapes():
 	Repeat NumberOfShapes times
RandomShape = Select random shape from ShapeList
RandomX = Generate random number between MinX and MaxX
RandomY = Generate random number between MinY and MaxY
Create RandomShape
Set position of RandomShape to (RandomX, RandomY)

Explanation: At game start, it spawns 100 randomly picked prefab objects (Just clouds right now) and scatters them within a minimum of (-10,  6) and (200, 12).

Terrain Creation
Pseudocode UML or Flowchart:
LevelGenerator
//—Initialization—
PlatformArray <- collection of platform prefabs
PlatformHolder <- Parent object for generated platforms
PlatformSpacing <- 18 game units
//—GameLoop—
	Generate random level length between 15 and 20
	CurrentPosition <- (0, 0, 0)
		
	For each platform in level length
		Select random platform from PlatformArray
		Spawn selected platform at CurrentPosition
		Set spawned platform parent to PlatformHolder
		Move CurrentPosition right by PlatformSpacing

Explanation: At game start, it picks a random number between 15 and 20 and makes a level of that length. It also picks random platforms from the list to build after one another using copied prefabs. You can change the platform spacing as well, which modifies the distance between where each platform spawns.
Plugin/DLL:
Description: A plugin from the unity asset store that allows you to see your selection history (Previously selected game objects) 
https://assetstore.unity.com/packages/tools/utilities/selection-history-184204 

Explanation: This plugin helps us navigate our unity workspace and speeds up our workflow.
