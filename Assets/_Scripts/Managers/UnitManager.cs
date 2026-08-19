using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Unity.VisualScripting;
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
        return (T)_units.Where(u=> u.Faction == faction).OrderBy(o => Random.value).First().UnitPrefab;
    }

    public void SetSelectedHero(BaseHero hero){
        SelectedHero = hero;
        MenuManager.Instance.ShowSelectedHero(hero);

        if (hero != null)
        {
            ShowHeroRange(hero.OccupiedTile);
        }

    }
    private void ShowHeroRange(Tile centerTile)
    {
     Vector2 pos = centerTile.transform.position;

     for(int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                if(x == 0 && y == 0) continue;

                Vector2 checkpos = new Vector2(pos.X + x, pos.Y + y)
                var tile = Gridmanager
            }
        }   
    }
}
