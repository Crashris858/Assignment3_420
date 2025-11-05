# Assignment9_25
This assignment was about using shaders and particles to create advanced textures, physics and joints for complex behaviors, and recasting to create a laser. I have a script in my GPU particles that creates a new particle material and connects to another shader script. I set the new particle material in the GPU script and then handle the color and wave position via the fragment shader in the shader script. I used a bounding box length of the Line2D and in the correct orientation to keep it within the laser's field. Next, I attached the chain to my character to represent a ponytail. The initial segment is already attached to the player, and the rest added via script and stored in their respective list. I had to turn off the collision for the ponytail segments, or else the intense movement plus the collision would quickly get out of hand. I wanted it to be more rigid, to work as a health bar, but still have the flowy appearance of a ponytail. Finally, A raycasr plus line2D simply creates a laser. The most difficult part was redefining the line2D points when colliding to change the length of the laser. If it detects the player, it will remove a portion of the ponytail. 

# Controls 
Move - WASD

Swap Gravity- IJKL
