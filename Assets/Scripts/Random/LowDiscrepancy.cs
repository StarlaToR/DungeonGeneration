using System;
using UnityEngine;

namespace Generation_Procedural
{
    public class HashFunction
    {
        unsafe public static int MurmurHash2(void* key, int len, int seed)
        {
            // r and m are mixing constants
            const int m = 0x5bd1e995;
            const int r = 24;
            int h = seed ^ len;

            char* data = (char*)key;

            while (len >= 4)
            {
                int k = *(int*)data;
                k *= m;
                k ^= k >> r;
                k *= m;
                h *= m;
                h ^= k;
                data += 4;
                len -= 4;
            }

            switch (len)
            {
                case 3:
                    h ^= data[2] << 16;
                    break;
                case 2:
                    h ^= data[1] << 8;
                    break;
                case 1:
                    h ^= data[0];
                    break;

            }


            h ^= h >> 13;
            h *= m;
            h ^= h >> 15;
            return h;
        }
    }

    public class Shuffler
    {

        private int m_numItems;
        private int m_index;
        private int m_nextPow4;
        private int m_seed;
        private int m_halfNumBits;
        private int m_rightMask;
        private int m_leftMask;

        public Shuffler(int numItems, int seed)
        {
            m_numItems = numItems;
            m_seed = seed;

            m_index = 0;
            m_nextPow4 = 4;

            while (m_numItems > m_nextPow4)
                m_nextPow4 *= 4;

            int numBits = 0;
            int mask = m_nextPow4 - 1;
            while (mask != 0)
            {
                mask = mask >> 1;
                numBits++;
            }

            m_halfNumBits = numBits / 2;
            m_rightMask = (1 << m_halfNumBits) - 1;
            m_leftMask = m_rightMask << m_halfNumBits;
        }


        public void Restart()
        {
            Restart(m_seed);
        }

        public void Restart(int seed)
        {
            m_seed = seed;
            m_index = 0;
        }

        public bool Shuffle(out int shuffleIndex)
        {
            shuffleIndex = -1;
            while (m_index < m_nextPow4)
            {
                shuffleIndex = NextNumber();

                if (shuffleIndex < m_numItems)
                    return true;
            }

            return false;
        }

        public bool ShuffleBackward(out int shuffleIndex)
        {
            shuffleIndex = -1;

            while (m_index > 1)
            {
                shuffleIndex = LastNumber();
                if (shuffleIndex < m_numItems)
                    return true;
            }

            return false;
        }


        private int NextNumber()
        {
            int ret = EncryptIndex(m_index);
            m_index++;
            return ret;
        }

        private int LastNumber()
        {
            int lastIndex = m_index - 2;
            int ret = EncryptIndex(lastIndex);

            m_index--;
            return ret;
        }


        unsafe private int EncryptIndex(int index)
        {
            int left = (index & m_leftMask) >> m_halfNumBits;
            int right = (index & m_rightMask);

            for (int i = 0; i < 4; ++i)
            {
                int newLeft = right;
                int newRight = left ^ (HashFunction.MurmurHash2(&right, sizeof(int), m_seed) & m_rightMask);

                left = newLeft;
                right = newRight;
            }

            return (left << m_halfNumBits) | right;
        }


    }



    public class LowDiscrepancy
    {

        /// <summary>
        /// Find the first 1 in a binary number
        /// </summary>
        /// <param name="n"></param>
        /// <returns></returns>
        private static int Ruler(int n)
        {
            int result = 0;
            while (n != 0 && (n & 1) == 0)
            {
                n /= 2;
                result++;
            }
            return result;
        }


        public static float[] SobelSequences(int samplesNumber)
        {
            float[] samplesArray = new float[samplesNumber];
            long sampleInt = 25;
            for (int i = 2; i < samplesNumber + 2; i++)
            {
                int ruler = Ruler(i + 1);
                long direction = (long)(1) << (31 - ruler);

                sampleInt = sampleInt ^ (long)Mathf.Abs(direction);
                samplesArray[i - 2] = ((float)sampleInt) / Mathf.Pow(2.0f, 32.0f);
            }

            return samplesArray;
        }



    }

    public static class RandomGenerator
    {
        private const int SAMPLES_SIZE = 10000;
        private static float[] m_samples = new float[SAMPLES_SIZE];
        private static Shuffler m_shuffler;

        private static bool m_isInitialize = false;
        private static int m_seed = 0;


        private static void Initialize()
        {
            m_isInitialize = true;
            m_samples = LowDiscrepancy.SobelSequences(SAMPLES_SIZE);
            m_shuffler = new Shuffler(SAMPLES_SIZE, m_seed);
        }

        public static float RandomFloat(float min, float max)
        {
            if (!m_isInitialize)
                Initialize();

            int index = 0;
            bool isState = m_shuffler.Shuffle(out index);
            if (!isState)
            {
                m_shuffler.Restart();
                m_shuffler.Shuffle(out index);
            }


            float range = max - min;
            if (range == 0)
            {
                return min + m_samples[index];
            } 
            return min + range * m_samples[index];
        }

        public static int RandomInt(int min, int max)
        {
            if (!m_isInitialize)
                Initialize();
            int index = 0;
            bool isState = m_shuffler.Shuffle(out index);
            if (!isState)
            {
                m_shuffler.Restart();
                m_shuffler.Shuffle(out index);
            }

            float range = max - min;
            int integerValue = 0;
            if (range == 0)
            {
                integerValue = (int)(m_samples[index]); ;
                return min + integerValue;
            }

            integerValue =  Mathf.FloorToInt (range * m_samples[index]); ;
            return min + integerValue;
        }

        public static void SetSeed(int seedSend)
        {
            m_seed = seedSend;
            m_shuffler = new Shuffler(SAMPLES_SIZE, m_seed);
        }

    }
}
