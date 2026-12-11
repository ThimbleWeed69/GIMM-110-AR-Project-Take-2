using System.Globalization;
using UnityEngine;

public class IndividualChunkManager : MonoBehaviour
{
    int idNumber;

    void Awake()
    {
        
    }

    protected void Initialize(int chunkIdNumber)
    {
        idNumber = chunkIdNumber;
    }
}
