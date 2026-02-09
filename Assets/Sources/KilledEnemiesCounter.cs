using UnityEngine;

namespace SuperCold
{
    // just counts killed enemies lol
    public class KilledEnemiesCounter : MonoBehaviour
    {
        public int Count
        {
            get; 
            private set; 
        }

        public void Add() => Count++;
    }
}