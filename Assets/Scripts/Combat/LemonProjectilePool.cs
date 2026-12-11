using System.Collections.Generic;
using UnityEngine;

namespace platform.Combat
{
    public class LemonProjectilePool : MonoBehaviour
    {
        [SerializeField] GameObject projectilePrefab;
        [SerializeField] int initialPoolSize = 10;
        
        List<GameObject> pool = new List<GameObject>();

        void Start()
        {
            for (int i = 0; i < initialPoolSize; i++)
            {
                AddProjectileToPool();
            }
        }

        GameObject AddProjectileToPool()
        {
            GameObject obj = Instantiate(projectilePrefab);

            obj.SetActive(false);
            pool.Add(obj);
            return obj;
        }

        public GameObject RequestProjectile()
        {
            foreach (GameObject obj in pool)
            {
                if (!obj.activeSelf)
                {
                    obj.SetActive(true);
                    return obj;
                }
            }

            GameObject newObj = AddProjectileToPool();
            newObj.SetActive(true);
            return newObj;
        }
        public int GetActiveCount()
        {
            int activeCount = 0;

            foreach (GameObject obj in pool)
            {
                if (obj.activeSelf)
                {
                    activeCount++;
                }
            }

            return activeCount;
        }
    }
}