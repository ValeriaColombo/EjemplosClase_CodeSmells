using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] private float gridCellSize = 1f;
    [SerializeField] private List<GameObject> terrainPrefabs;
    [SerializeField] private GameObject player;

    private List<List<GameObject>> grid;
    private Vector2Int characterPosition;
    private List<List<TerrainType>> map;

    private void Start()
    {
        MapBuilder mapBuilder = new MapBuilder();
        map = mapBuilder.GenerateMap();
        characterPosition = mapBuilder.GetStartPosition();

        InitializeMap(map, characterPosition);
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveCharacter(-1, 0);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveCharacter(1, 0);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            MoveCharacter(0, 1);
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            MoveCharacter(0, -1);
        }
    }

    private void MoveCharacter(int movx, int movy)
    {
        var posibleNewPosition = GetPosibleNewPosition(movx, movy);
        if (CheckIsValidPosition(posibleNewPosition))
        {
            MoveCharacter(posibleNewPosition);
            CheckWinCondition();
        }
    }

    private Vector2Int GetPosibleNewPosition(int movx, int movy)
    {
        return new Vector2Int(characterPosition.x + movx, characterPosition.y + movy);
    }

    private bool CheckIsValidPosition(Vector2Int position)
    {
        return position.x >= 0 &&
            position.x < map[position.y].Count &&
            position.y < map.Count &&
            position.y >= 0 &&
        map[position.y][position.x] != TerrainType.TREE;
    }

    private void MoveCharacter(Vector2Int newPosition)
    {
        characterPosition = newPosition;

        GameObject gridCell = grid[characterPosition.y][characterPosition.x];
        player.transform.SetParent(gridCell.transform);
        player.transform.localPosition = Vector3.zero;
    }

    private void CheckWinCondition()
    {
        if (map[characterPosition.y][characterPosition.x] == TerrainType.FINISH)
            Debug.Log("YOU WIN!!!");
    }

    public void InitializeMap(List<List<TerrainType>> map, Vector2Int characterPosition)
    {
        grid = new List<List<GameObject>>();

        for (var row = 0; row < map.Count; row++)
        {
            var gridRow = new List<GameObject>();
            for (var column = 0; column < map[row].Count; column++)
            {
                var terrainType = map[row][column];

                var gridCell = Instantiate(terrainPrefabs[(int)terrainType], transform);
                gridCell.transform.localPosition = new Vector3(column * gridCellSize, row * gridCellSize, 1);
                gridRow.Add(gridCell);
            }
            grid.Add(gridRow);
        }

        GameObject startGridCell = grid[characterPosition.y][characterPosition.x];
        player.transform.SetParent(startGridCell.transform);
        player.transform.localPosition = Vector3.zero;
    }
}
