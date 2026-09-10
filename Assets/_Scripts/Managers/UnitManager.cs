using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

public class UnitManager : MonoBehaviour
{
    public static UnitManager Instance;
    private List<ScriptableUnit> _units;

    public BaseHero SelectedHero;
    public List<Tile> _rangeTiles = new List<Tile>();
    void Awake(){
        Instance = this;
        _units = Resources.LoadAll<ScriptableUnit>("Units").ToList();
    }

    public void SpawnHeros() {
        var heroCount =1;
        for (int i = 0; i < heroCount; i++){
            var randomPrefab = GetRandomUnit<BaseHero>(Faction.Hero);
            var spawedHero = Instantiate(randomPrefab);
            var randomSpawnTile = GridManager.Instance.GetHeroSpawnTile();

            randomSpawnTile.SetUnit(spawedHero);
        }
        GameManager.Instance.ChangeState(GameState.SpawnEnemies);
    }
        public void SpawnEnemies() {
        var enemyCount =1;
        for (int i = 0; i < enemyCount; i++){
            var randomPrefab = GetRandomUnit<BaseEnemy>(Faction.Enemy);
            var spawedEnemy = Instantiate(randomPrefab);
            var randomSpawnTile = GridManager.Instance.GetEnemySpawnTile();

            randomSpawnTile.SetUnit(spawedEnemy);
        }
        GameManager.Instance.ChangeState(GameState.HeroesTurn);
    }

    private T GetRandomUnit<T>(Faction faction) where T : BaseUnit {
        return (T)_units.Where(u=> u.Faction == faction).OrderBy(o => UnityEngine.Random.value).First().UnitPrefab;
    }

    public void SetSelectedHero(BaseHero hero){
        ClearRangeHighlights();
        SelectedHero = hero;
        MenuManager.Instance.ShowSelectedHero(hero);

        if (hero != null)
        {
            ShowHeroRange(hero.OccupiedTile);
        }

    }
    private void ShowHeroRange(Tile centerTile)
    {
     UnityEngine.Vector2 pos = centerTile.transform.position;
     int rollRange = 1;
     for (int x = -rollRange; x <= rollRange; x++)
    {
        for (int y = -rollRange; y <= rollRange; y++)
            {
                if(x == 0 && y == 0) continue;

                if (Mathf.Abs(x) + Mathf.Abs(y) > rollRange) continue;

                UnityEngine.Vector2 checkpos = new UnityEngine.Vector2(pos.x + x, pos.y + y);
                var tile = GridManager.Instance.GetTileAtPosition(checkpos);

                if (tile != null && tile._IsWalkable)
                {
                    tile.SetMoveHighlight(true);
                    _rangeTiles.Add(tile);
                }
            }
        }   
    }
    private void ClearRangeHighlights()
    {
        foreach (var tile in _rangeTiles)
        {
            tile.SetMoveHighlight(false);
        }
        _rangeTiles.Clear();
    }
}
