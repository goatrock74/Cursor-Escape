using UnityEngine;

[CreateAssetMenu(fileName ="So",menuName = "SO/Create",order =3)]
public class TrapDataSO : ScriptableObject
{
    [field: SerializeField] public int Speed { get; private set; } = 3;
    [field: SerializeField] public float ChangeInterval { get; private set; } = 7f;
    [field:SerializeField] public float TurnSmooting { get; private set; } = 3f;
}    //어트리뷰트 생성
   
