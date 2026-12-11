using System.Globalization;
using UnityEngine;

public class IndividualChunkManager : MonoBehaviour
{
    public int idNumber;

    void Awake()
    {
        
    }

    public void Initialize(int chunkIdNumber)
    {
        idNumber = chunkIdNumber;
    }
}
