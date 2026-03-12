using UnityEngine;
using Random = System.Random;

namespace Project.Scripts.Fractures
{
    public class FractureThis : MonoBehaviour
    {
        [SerializeField] private Anchor anchor = Anchor.Bottom;
        [SerializeField] private int chunks = 500;
        [SerializeField] private float density = 50;
        [SerializeField] private float internalStrength = 100;

        [SerializeField] private Material insideMaterial;
        [SerializeField] private Material outsideMaterial;

        private Random rng = new Random();

        private void Start()
        {
            // 确保碎裂游戏物体
            FractureGameobject();
            
            gameObject.SetActive(false);  // 设置物体不再显示原始模型，防止视觉重叠
        }

        public ChunkGraphManager FractureGameobject()
        {
            var seed = rng.Next();
            Debug.Log("的确破碎物体");
            // 通过 Fracture 插件的 FractureGameObject 方法进行碎裂
            return Fracture.FractureGameObject(
                gameObject,
                anchor,
                seed,
                chunks,
                insideMaterial,
                outsideMaterial,
                internalStrength,
                density
            );
           
        }
    }
}