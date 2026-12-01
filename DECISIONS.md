\# DECISIONS.md



\## Week 11: Three Enemy Types



2026-11-09 Asked Claude for the enemy scripts (Patroller, Shooter, Charger). It gave me the code with state machines. I did not just paste it: I asked it to explain how each script works, so I can explain it at the defense.



2026-11-09 Asked Claude to explain the states of each enemy and how they switch (for example Patrol -> Chase -> Attack). Read the explanation and checked it against the code in Unity.



2026-11-10 Set up the enemies in my level myself: placed the three enemy types, set up the NavMesh / waypoints, and connected them to the player.



2026-11-10 Tuned the numbers myself in the Inspector (speed, vision range, wind-up, cooldown, damage).






\## Week 13: Juice Pass



2026-11-30 Asked Claude Code for CameraShake, HitStop, HitFlash, an FPS counter and an editor tool that builds the particle prefabs and the URP Volume. I read every script and checked the values against the lecture.



2026-11-30 The lecture's CameraShake sets localPosition, but my CameraFollow moves the camera every LateUpdate and would erase the shake. Shake now removes its old offset in Update and adds a new one after the follow (execution order 1000).



2026-11-30 Found a time bug: pausing during a 0.05 s hit stop would set timeScale back to 1 under the pause panel. PauseManager now calls HitStop.Cancel() first.



2026-11-30 Boss and player death loaded the next scene instantly, so the death effect was never seen. Added a short delay with WaitForSecondsRealtime (not WaitForSeconds, which never ends at timeScale 0).



2026-11-30 Bloom threshold 1.0 and the additive particle material is HDR x1.6, so only the sparks glow and the level art and HUD stay clean. Coin and heart pickups get particles only, no shake.
