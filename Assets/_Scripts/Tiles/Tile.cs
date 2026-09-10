using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class Tile : MonoBehaviour
{
  public string TileName;
  [SerializeField] protected SpriteRenderer _renderer;
  [SerializeField] private GameObject _highlight;
  [SerializeField] private GameObject _moveHighlight;
  [SerializeField] public bool _IsWalkable;


  public BaseUnit OccupiedUnit;
  public bool Walkable => _IsWalkable && OccupiedUnit == null;
    public virtual void Init(int x, int y) {
  
  }

  void OnMouseEnter() {
    _highlight.SetActive(true);
    MenuManager.Instance.ShowTileInfo(this);
    
  }
  void OnMouseExit() {
    _highlight.SetActive(false);
    MenuManager.Instance.ShowTileInfo(null);
    
  }

  void OnMouseDown(){
    if(GameManager.Instance.GameState != GameState.HeroesTurn) return;

    if (OccupiedUnit!= null){
      if(OccupiedUnit.Faction == Faction.Hero) UnitManager.Instance.SetSelectedHero((BaseHero)OccupiedUnit);
      else{
        if(UnitManager.Instance.SelectedHero != null && _moveHighlight.activeSelf){
          var enemy = (BaseEnemy) OccupiedUnit;

          if (enemy.Faction == Faction.Enemy)
          {
            enemy._health -= UnitManager.Instance.SelectedHero._attack;
            if (enemy._health <= 0 ) {
              OccupiedUnit = null;
              Destroy(enemy.gameObject);
          }
          }
          UnitManager.Instance.SetSelectedHero(null);
        }

      }

    }
    else{
      if (UnitManager.Instance.SelectedHero != null){
        if (_moveHighlight.activeSelf)
        {
          SetUnit(UnitManager.Instance.SelectedHero); 
        }
        else
        {
          UnitManager.Instance.SetSelectedHero(null);
        }
      }
    }

  }

  public void SetUnit(BaseUnit unit){
    if(unit.OccupiedTile != null) unit.OccupiedTile.OccupiedUnit = null;
    if(_IsWalkable == true){
      unit.transform.position = transform.position;
      OccupiedUnit = unit;
      unit.OccupiedTile = this;
      UnitManager.Instance.SetSelectedHero(null);
    }
  }
  public void SetMoveHighlight(bool active)
  {
    _moveHighlight?.SetActive(active);
  }
}
