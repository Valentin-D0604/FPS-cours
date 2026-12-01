using System.Collections;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    [SerializeField] InventoryManager Inventory;
    [SerializeField] InputController inputs;
    [SerializeField] PlayerAnimator playerAnimator;

    private bool changingWeapon;

    void Start()
    {
        Inventory.Init();
        playerAnimator.RefreshWeaponSetup();
    }

    void Update()
    {
        CheckInputs();
    }

    public void CheckInputs()
    {
        float ScrollUp = inputs.ScrollUpValue;
        float ScrollDown = inputs.ScrollDownValue;

        if (ScrollUp != 0) TryChangeWeapon(Inventory.GetNextIndex());
        else if (ScrollDown != 0) TryChangeWeapon(Inventory.GetLastIndex());
    }

    private void TryChangeWeapon(int index)
    {
        if (changingWeapon || index == Inventory.GetIndex())
            return;

        StartCoroutine(EquipRoutine(index));
    }

    private IEnumerator EquipRoutine(int index)
    {
        changingWeapon = true;

        if (!playerAnimator.IsHolstered)
        {
            playerAnimator.Holster();
            yield return new WaitUntil(() => !playerAnimator.IsHolstering);
        }

        Inventory.Equip(index);
        playerAnimator.RefreshWeaponSetup();

        playerAnimator.Unholster();

        changingWeapon = false;
    }
}