using UnityEngine;

namespace Generation_Procedural
{
    public class Test_Random_Code : MonoBehaviour
    {
        public Shuffler shuffler;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            float[] samplesArray = LowDiscrepancy.SobelSequences(10);
            shuffler = new Shuffler(10, 3352);

            Debug.Log("---- Base Sobel Value ----");
            for (int i = 0; i < samplesArray.Length; i++)
            {
                Debug.Log("Index " + i + " : " + samplesArray[i]);
            }


            Debug.Log(" --- Shuffler Value----");
            int x = 0;
            for (int i = 0; i < samplesArray.Length; i++)
            {
                bool isValid = shuffler.Shuffle(out x);
                Debug.Log("Index " + i + " : " + samplesArray[x]);
            }


            Debug.Log(" --- Random Generator Value----");
            for (int j = 0; j < 100; j++)
            {
                RandomGenerator.SetSeed(Random.Range(0, 5));
                for (int i = 0; i < 3; i++)
                {
                    float value = RandomGenerator.RandomFloat(50, 100);
                    Debug.Log("Value create " + i + " : " + value);
                }
            }



        }

    }


}

