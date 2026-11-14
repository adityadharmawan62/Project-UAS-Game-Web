using UnityEngine;

public class Block : MonoBehaviour
{
    public BlockType blockType;
}

public enum BlockType
{
    Brick,
    Bronze, 
    Steel
}
