#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.InputSystem;

using System.Linq;
using System.Collections.Generic;

using Editors.Maker;

using Gameplay.Characters.Player;
using Gameplay.System;

namespace Editors.Generater
{
    [ExecuteInEditMode]
    [RequireComponent(typeof(TagMaker))]
    [RequireComponent(typeof(LayerMaker))]
    [RequireComponent(typeof(GroundChecker))]
    public class HitboxGenerater : MonoBehaviour
    {
        private static GameObject _target;
        private static string _hitbox = "Hitbox";
        private static string _playerCapsule = "PlayerCapsule";
        private static string _groundChecker = "GroundChecker";

        static List<string> BoneStructure = new List<string>()
        {
            "Hips", "Hitbox_Torso", "LeftUpLeg", "Hitbox_LeftUpLeg", "LeftLeg", "Hitbox_LeftLeg", "LeftFoot",
            "Hitbox_LeftFoot", "LeftToeBase", "GroundChecker_L", "LeftToe_End", "PlayerCapsule", "RightUpLeg",
            "Hitbox_RightUpLeg", "RightLeg", "Hitbox_RightLeg", "RightFoot", "Hitbox_RightFoot", "RightToeBase",
            "GroundChecker_R", "RightToe_End", "Spine", "Spine1", "Spine2", "LeftShoulder", "LeftArm", "Hitbox_LeftArm",
            "LeftForeArm", "Hitbox_LeftForeArm", "LeftHand", "Hitbox_LeftHand", "LeftHandIndex1", "LeftHandIndex2",
            "LeftHandIndex3", "LeftHandIndex4", "LeftHandMiddle1", "LeftHandMiddle2", "LeftHandMiddle3",
            "LeftHandMiddle4", "LeftHandPinky1", "LeftHandPinky2", "LeftHandPinky3", "LeftHandPinky4", "LeftHandRing1",
            "LeftHandRing2", "LeftHandRing3", "LeftHandRing4", "LeftHandThumb1", "LeftHandThumb2", "LeftHandThumb3",
            "LeftHandThumb4", "Neck", "Head", "HeadTop_End", "Hitbox_Head", "Hitbox_Neck", "RightShoulder", "RightArm",
            "Hitbox_RightArm", "RightForeArm", "Hitbox_RightForeArm", "RightHand", "Hitbox_RightHand",
            "RightHandIndex1", "RightHandIndex2", "RightHandIndex3", "RightHandIndex4", "RightHandMiddle1",
            "RightHandMiddle2", "RightHandMiddle3", "RightHandMiddle4", "RightHandPinky1", "RightHandPinky2",
            "RightHandPinky3", "RightHandPinky4", "RightHandRing1", "RightHandRing2", "RightHandRing3",
            "RightHandRing4", "RightHandThumb1", "RightHandThumb2", "RightHandThumb3", "RightHandThumb4"
        };

        static List<string> tags = new List<string>()
            { "CharacterSkeleton", "Hitbox_Head", "Hitbox_Torso", "Hitbox_Arm", "Hitbox_Leg", "GroundChecker" };

        enum ColliderType
        {
            Sphere,
            Capsule,
            Box
        }

        enum HitboxType
        {
            Head,
            Torso,
            Arm,
            Leg
        }

        [MenuItem("Tools/Hitbox Generater")]
        static void ClickGenerateHitbox()
        {
            if (Selection.activeGameObject == null)
            {
                Debug.LogWarning("Root GameObject를 선택하십시오.");
                return;
            }

            foreach (var t in tags)
            {
                TagMaker.MakeTag(t);
            }

            _target = Selection.activeTransform.gameObject;

            GameObject playerCapsule = FindDeepChild(_target, "PlayerCapsule");
            GameObject groundCheckerL = FindDeepChild(_target, "GroundChecker_L");
            GameObject groundCheckerR = FindDeepChild(_target, "GroundChecker_R");
            
            GenerateHitbox();
            
            SetUp(playerCapsule, groundCheckerL, groundCheckerR);
        }

        private static GameObject FindDeepChild(GameObject target, string targetName)
        {
            if (target.name == targetName) return target;

            foreach (Transform child in target.transform)
            {
                GameObject result = FindDeepChild(child.gameObject, targetName);
                if (result != null) return result;
            }

            return null;
        }

        private static bool CheckBoneStructure()
        {
            Transform hips = _target.transform.Find("Hips");
            if (hips == null)
            {
                Debug.LogWarning($"선택한 '{_target.name}' 아래에 'Hips' 본이 존재하지 않습니다.");
                return false;
            }

            List<string> actualHierarchy = new List<string>();

            CollectHierarchy(hips, actualHierarchy);

            var missing = BoneStructure.Except(actualHierarchy).ToList();
            var extra = actualHierarchy.Except(BoneStructure).ToList();

            Debug.Log("Bone 확인이 끝났습니다.");

            if (missing.Count > 0)
                Debug.LogWarning("Bone이 부족합니다: " + string.Join(", ", missing));
            if (extra.Count > 0)
                Debug.LogWarning("추가적인 Bone이 존재합니다: " + string.Join(", ", extra));
            if (missing.Count == 0 && extra.Count == 0)
            {
                Debug.Log("Bone이 완벽하게 일치합니다!");
                return true;
            }

            return false;
        }

        private static void CollectHierarchy(Transform node, List<string> list)
        {
            list.Add(node.name);

            foreach (Transform child in node)
            {
                CollectHierarchy(child, list);
            }
        }

        private static void CreateCollider(GameObject obj, ColliderType colliderType)
        {
            switch (colliderType)
            {
                case ColliderType.Capsule:
                    if (obj.GetComponent<CapsuleCollider>() == null)
                    {
                        obj.AddComponent<CapsuleCollider>();
                        obj.GetComponent<CapsuleCollider>().isTrigger = true;
                    }

                    break;
                case ColliderType.Sphere:
                    if (obj.GetComponent<SphereCollider>() == null)
                    {
                        obj.AddComponent<SphereCollider>();
                        obj.GetComponent<SphereCollider>().isTrigger = true;
                    }

                    break;
                case ColliderType.Box:
                    if (obj.GetComponent<BoxCollider>() == null)
                    {
                        obj.AddComponent<BoxCollider>();
                        obj.GetComponent<BoxCollider>().isTrigger = true;
                    }

                    break;
            }

            DestroyMesh(obj);
        }

        private static void DestroyMesh(GameObject obj)
        {
            if (obj.GetComponent<MeshFilter>() != null)
                DestroyImmediate(obj.GetComponent<MeshFilter>());
            if (obj.GetComponent<MeshRenderer>() != null)
                DestroyImmediate(obj.GetComponent<MeshRenderer>());
        }

        private static void ChangeHitboxTag(string objName, HitboxType hitboxType)
        {
            GameObject obj = GameObject.Find(objName);

            if (obj != null)
            {
                switch (hitboxType)
                {
                    case HitboxType.Head:
                        obj.tag = "Hitbox_Head";
                        break;
                    case HitboxType.Torso:
                        obj.tag = "Hitbox_Torso";
                        break;
                    case HitboxType.Arm:
                        obj.tag = "Hitbox_Arm";
                        break;
                    case HitboxType.Leg:
                        obj.tag = "Hitbox_Leg";
                        break;
                }
            }
        }

        private static void SetUp(GameObject playerCapsule, GameObject groundCheckerL, GameObject groundCheckerR)
        {
            _target.AddComponent<PlayerController>();
            _target.AddComponent<PlayerHandler>();
            _target.AddComponent<PlayerInput>();
            _target.AddComponent<GroundChecker>();
            
            _target.GetComponent<GroundChecker>().groundCheckerL = groundCheckerL.transform;
            _target.GetComponent<GroundChecker>().groundCheckerR = groundCheckerR.transform;
            
            playerCapsule.GetComponent<CapsuleCollider>().isTrigger = false;
            
            playerCapsule.AddComponent<Rigidbody>();
            playerCapsule.GetComponent<Rigidbody>().automaticCenterOfMass = true;
            playerCapsule.GetComponent<Rigidbody>().automaticInertiaTensor = true;
            playerCapsule.GetComponent<Rigidbody>().isKinematic = false;
            playerCapsule.GetComponent<Rigidbody>().useGravity = true;
            playerCapsule.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.Interpolate;
            playerCapsule.GetComponent<Rigidbody>().collisionDetectionMode = CollisionDetectionMode.Discrete;
            playerCapsule.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
            
        }
        
        private static void GenerateHitbox()
        {
            if (!CheckBoneStructure()) return;

            Debug.Log("Root GameObject가 선택되었고, Hitbox를 생성합니다!");


            Transform[] allChildren = _target.GetComponentsInChildren<Transform>();

            List<string> capsuleObjects = new List<string>() { "Arm", "Leg", "Torso", "Capsule", "Neck" };
            List<string> sphereObjects = new List<string>() { "Head", "GroundChecker_L", "GroundChecker_R" };
            List<string> boxObjects = new List<string>() { "Foot", "Hand" };

            List<string> torsoObjects = new List<string>() { "Hitbox_Torso", "Hitbox_Neck" };
            List<string> armObjects = new List<string>()
            {
                "Hitbox_LeftArm", "Hitbox_LeftForeArm", "Hitbox_LeftHand", "Hitbox_RightArm", "Hitbox_RightForeArm",
                "Hitbox_RightHand"
            };
            List<string> legObjects = new List<string>()
            {
                "Hitbox_LeftLeg", "Hitbox_LeftUpLeg", "Hitbox_LeftFoot", "Hitbox_RightLeg", "Hitbox_RightUpLeg",
                "Hitbox_RightFoot"
            };
            List<string> headObjects = new List<string>() { "Hitbox_Head" };
            List<string> groundCheckerObjects = new List<string>() { "GroundChecker_L", "GroundChecker_R" };

            foreach (var child in allChildren)
            {
                if (child.name == _target.name)
                {
                    child.tag = "CharacterSkeleton";
                    continue;
                }

                if (child.gameObject.name.Contains(_hitbox) || child.gameObject.name.Contains(_playerCapsule) ||
                    child.gameObject.name.Contains(_groundChecker))
                {
                    foreach (var col in capsuleObjects)
                    {
                        if (child.gameObject.name.Contains(col))
                        {
                            CreateCollider(child.gameObject, ColliderType.Capsule);
                        }
                    }

                    foreach (var sph in sphereObjects)
                    {
                        if (child.gameObject.name.Contains(sph))
                        {
                            CreateCollider(child.gameObject, ColliderType.Sphere);
                        }
                    }

                    foreach (var box in boxObjects)
                    {
                        if (child.gameObject.name.Contains(box))
                        {
                            CreateCollider(child.gameObject, ColliderType.Box);
                        }
                    }

                    foreach (var groundChecker in groundCheckerObjects)
                    {
                        if (child.gameObject.name.Contains(groundChecker))
                        {
                            CreateCollider(child.gameObject, ColliderType.Sphere);
                            child.tag = "GroundChecker";
                        }
                    }
                }
            }

            foreach (var torso in torsoObjects)
            {
                ChangeHitboxTag(torso, HitboxType.Torso);
            }

            foreach (var arm in armObjects)
            {
                ChangeHitboxTag(arm, HitboxType.Arm);
            }

            foreach (var leg in legObjects)
            {
                ChangeHitboxTag(leg, HitboxType.Leg);
            }

            foreach (var head in headObjects)
            {
                ChangeHitboxTag(head, HitboxType.Head);
            }

            Debug.Log("완료되었습니다!");
        }
    }
}
#endif