// Copyright 2026 https://yuewu.dev/en  All Rights Reserved.

using UnrealBuildTool;

public class GenericEffectsSystem : ModuleRules
{
	public GenericEffectsSystem(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = ModuleRules.PCHUsageMode.UseExplicitOrSharedPCHs;
		
		PublicIncludePaths.AddRange(
			new string[] {
				// ... add public include paths required here ...
			}
			);
				
		
		PrivateIncludePaths.AddRange(
			new string[] {
				// ... add other private include paths required here ...
			}
			);
			
		
		PublicDependencyModuleNames.AddRange(
			new string[]
			{
				"Core",
				"PhysicsCore",
				// ... add other public dependencies that you statically link with here ...
			}
			);
			
		
		PrivateDependencyModuleNames.AddRange(
			new string[]
			{
				"CoreUObject",
				"Engine",
				"GameplayTags",
				"Niagara", 
				"DeveloperSettings"
				// ... add private dependencies that you statically link with here ...	
			}
			);

		// UE 5.9 moved Cascade/UParticleSystem out of Engine into the CascadeRuntime plugin module.
		if (Target.Version.MajorVersion > 5 || (Target.Version.MajorVersion == 5 && Target.Version.MinorVersion >= 9))
		{
			PublicDependencyModuleNames.Add("CascadeRuntime");
		}
		
		
		DynamicallyLoadedModuleNames.AddRange(
			new string[]
			{
				// ... add any modules that your module loads dynamically here ...
			}
			);
	}
}
