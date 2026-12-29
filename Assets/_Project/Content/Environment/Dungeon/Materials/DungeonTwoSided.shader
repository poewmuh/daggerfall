Shader "Game/Dungeon/Two Sided Lit"
{
	Properties
	{
		[MainTexture] _BaseMap("Base Map", 2D) = "white" {}
		[MainColor] _BaseColor("Base Color", Color) = (1, 1, 1, 1)
		_SpecColor("Specular", Color) = (0.2, 0.2, 0.2, 1)
		_Smoothness("Smoothness", Range(0, 1)) = 0
		[Toggle(_ALPHATEST_ON)] _AlphaClip("Alpha Clipping", Float) = 0
		_Cutoff("Threshold", Range(0, 1)) = 0.5
		[HideInInspector] _Cull("Cull", Float) = 0
		[HideInInspector] _Surface("Surface", Float) = 0
		[HideInInspector] _WorkflowMode("Workflow", Float) = 0
	}

	SubShader
	{
		Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "Geometry" }
		Cull Off

		Pass
		{
			Name "ForwardLit"
			Tags { "LightMode" = "UniversalForwardOnly" }

			HLSLPROGRAM
			#pragma target 3.0
			#pragma vertex TwoSidedVertex
			#pragma fragment TwoSidedFragment
			#pragma shader_feature_local _ALPHATEST_ON
			#pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
			#pragma multi_compile _ _ADDITIONAL_LIGHTS
			#pragma multi_compile_fragment _ _ADDITIONAL_LIGHT_SHADOWS
			#pragma multi_compile_fragment _ _SHADOWS_SOFT _SHADOWS_SOFT_LOW _SHADOWS_SOFT_MEDIUM _SHADOWS_SOFT_HIGH
			#pragma multi_compile_fragment _ _SCREEN_SPACE_OCCLUSION
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BLENDING
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_BOX_PROJECTION
			#pragma multi_compile_fragment _ _REFLECTION_PROBE_ATLAS
			#pragma multi_compile _ _CLUSTER_LIGHT_LOOP
			#pragma multi_compile _ LIGHTMAP_ON
			#pragma multi_compile _ USE_LEGACY_LIGHTMAPS
			#pragma multi_compile_instancing

			#define _SPECULAR_SETUP 1
			#define EVALUATE_SH_VERTEX 1
			#include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Fog.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitForwardPass.hlsl"

			Varyings TwoSidedVertex(Attributes input)
			{
				Varyings output = LitPassVertex(input);
				#ifndef LIGHTMAP_ON
					output.vertexSH = 0.5h * (output.vertexSH + SampleSHVertex(-output.normalWS));
				#endif
				return output;
			}

			half4 TwoSidedFragment(Varyings input, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
			{
				input.normalWS *= IS_FRONT_VFACE(face, 1.0h, -1.0h);
				half4 color;
				LitPassFragment(input, color);
				return color;
			}
			ENDHLSL
		}

		Pass
		{
			Name "DepthNormals"
			Tags { "LightMode" = "DepthNormalsOnly" }

			HLSLPROGRAM
			#pragma target 3.0
			#pragma vertex DepthNormalsVertex
			#pragma fragment TwoSidedDepthNormals
			#pragma shader_feature_local _ALPHATEST_ON
			#pragma multi_compile_fragment _ _GBUFFER_NORMALS_OCT
			#pragma multi_compile_instancing
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitInput.hlsl"
			#include "Packages/com.unity.render-pipelines.universal/Shaders/LitDepthNormalsPass.hlsl"

			half4 TwoSidedDepthNormals(Varyings input, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
			{
				input.normalWS *= IS_FRONT_VFACE(face, 1.0h, -1.0h);
				half4 normal;
				DepthNormalsFragment(input, normal);
				return normal;
			}
			ENDHLSL
		}

		UsePass "Universal Render Pipeline/Lit/ShadowCaster"
		UsePass "Universal Render Pipeline/Lit/DepthOnly"
		UsePass "Universal Render Pipeline/Lit/Meta"
	}
}
