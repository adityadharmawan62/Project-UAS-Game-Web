using UnityEngine;

public class Block : MonoBehaviour
{
    public BlockType blockType;

    [Header("Only Bronze Block")]
    public int mediumTankShotsCountForBronzeBlock;
    public int destroyerTankShotsCountForBronzeBlock;
    public int lightTankShotsCountForBronzeBlock;
    public int bossShotsCountForBronzeBlock;
}

public enum BlockType
{
    Brick,
    Bronze, 
    Steel
}
