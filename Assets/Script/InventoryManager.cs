using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    private InfimaGames.LowPolyShooterPack.WeaponBehaviour[] weapons;
    private InfimaGames.LowPolyShooterPack.WeaponBehaviour equipped;
    private int Index = -1;
    
    public int GetIndex() => Index;
    public InfimaGames.LowPolyShooterPack.WeaponBehaviour GetEquipped() => equipped;
    
    public void Init(int StartingWeapon = 0)
    {
        GameObject parent = transform.root.gameObject;
        weapons = parent.GetComponentsInChildren<InfimaGames.LowPolyShooterPack.WeaponBehaviour>(true);
            
        foreach (InfimaGames.LowPolyShooterPack.WeaponBehaviour weapon in weapons)
            weapon.gameObject.SetActive(false);
        
        Equip(StartingWeapon);
    }
    
    public InfimaGames.LowPolyShooterPack.WeaponBehaviour Equip(int index)
    {
        if (weapons == null)
            return equipped;
            
        if (index > weapons.Length - 1)
            return equipped;

        if (Index == index)
            return equipped;
            
        if (equipped != null)
            equipped.gameObject.SetActive(false);

        Index = index;
        equipped = weapons[Index];
        equipped.gameObject.SetActive(true);

        return equipped;
    }
    
    public int GetLastIndex()
    {
        int newIndex = Index - 1;
        if (newIndex < 0)
            newIndex = weapons.Length - 1;

        return newIndex;
    }

    public int GetNextIndex()
    {
        int newIndex = Index + 1;
        if (newIndex > weapons.Length - 1)
            newIndex = 0;

        return newIndex;
    }
}
