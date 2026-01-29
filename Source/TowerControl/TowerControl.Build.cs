// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class TowerControl : ModuleRules
{
	public TowerControl(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"TowerControl",
			"TowerControl/Variant_Platforming",
			"TowerControl/Variant_Platforming/Animation",
			"TowerControl/Variant_Combat",
			"TowerControl/Variant_Combat/AI",
			"TowerControl/Variant_Combat/Animation",
			"TowerControl/Variant_Combat/Gameplay",
			"TowerControl/Variant_Combat/Interfaces",
			"TowerControl/Variant_Combat/UI",
			"TowerControl/Variant_SideScrolling",
			"TowerControl/Variant_SideScrolling/AI",
			"TowerControl/Variant_SideScrolling/Gameplay",
			"TowerControl/Variant_SideScrolling/Interfaces",
			"TowerControl/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
