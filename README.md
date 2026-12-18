# GED_FinalExam_AK

The scene setup is very basic, copying Space Invaders with basic Unity Primitives. UI have basic side to side movement with shooting. Aliens move unlike the orginal game but animated side to side instead. 

The Singleton is used to orignally for my factory manager to ensure that was a singular instance but after cahnging it for my observer I am using my singleton for my player shooting to ensure the player isnt shooting 2 bullets at the same time and doing unesscary double checks. 

The factory pattern is used for the enemies. With time constraints and debugging I wasn't able to get it to full but work basically it was to create different enemies (ideally in different places on a grid) and when hit by bullets they would be set inactive and the amount they were worth according to their enemy1,2,3 would be added to the score. 

Observer/State, achievements for getting 50, 100 points. Set up but with time constraints not implemented with UI. The subscribers (these 2 achievements) are their own scripts that observer the simple count script (used when factory manger was not working) and the script counts based on which enemy has been hit then when the points are reached the subscriber is notified then detached. 

DirtyFlag/Object Pooling  My object pool is for the bullets. Bullets are created then sent to a pool of 8 bullets. they spawn from the player and with vector 2 of 0,1 they are shot straight up towards enemies. 

Plugin I used a Unity Asset Store Plugin which is called PrimeTween. PrimeTween is a managed unity plugin made with C#, It introduces new functionality and methods for animation to Unity in better simplified way to use it. 


----
Everything used was from pass lectures or resources within lectures and changed by me. Things indicated as boilerplates are lecture based things I have modified with no direct copying from sources online or AI. No code help was used via google besides some minor syntax things in unity document. No art assets were used either. 
}
