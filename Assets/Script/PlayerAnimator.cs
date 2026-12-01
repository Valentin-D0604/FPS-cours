using System;
using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Animator characterAnimator;
    [SerializeField] private InputController inputs;
    [SerializeField] InventoryManager Inventory;

    [Header("Animation")]
    [SerializeField] private float dampTimeLocomotion = 0.25f;
    [SerializeField] private float dampTimeAiming = 0.3f;

    private bool aiming;
    private bool running;
    private static readonly int HashAimingAlpha = Animator.StringToHash("Aiming");
    private static readonly int HashMovement = Animator.StringToHash("Movement");

    private InfimaGames.LowPolyShooterPack.WeaponBehaviour equippedWeapon;

    private bool holstered;
    private bool holstering;
    private int layerHolster;

    public bool IsHolstered => holstered;
    public bool IsHolstering => holstering;
    public bool IsAiming => aiming;

    void Update()
    {
        UpdateAnimator();
    }

    private void UpdateAnimator()
    {
        bool moving = inputs.moveDirection != Vector2.zero;

        aiming = inputs.SecondaryHeld && CanAim();
        running = moving && !aiming;

        characterAnimator.SetFloat(HashMovement, Mathf.Clamp01(inputs.moveDirection.magnitude), dampTimeLocomotion, Time.deltaTime);

        characterAnimator.SetFloat(HashAimingAlpha, Convert.ToSingle(aiming), 0.25f * dampTimeAiming, Time.deltaTime);

        const string boolNameAim = "Aim";
        characterAnimator.SetBool(boolNameAim, aiming);

        const string boolNameRun = "Running";
        characterAnimator.SetBool(boolNameRun, running);
    }

    private bool CanAim()
    {
        return !holstered && !holstering;
    }

    public void RefreshWeaponSetup()
    {
        if (Inventory == null)return;
        
        if (characterAnimator == null) return;
        
        equippedWeapon = Inventory.GetEquipped();
        if (equippedWeapon == null) return;
        
        var newController = equippedWeapon.GetAnimatorController();
        if (newController == null)return;
        
        characterAnimator.runtimeAnimatorController = newController;

        layerHolster = characterAnimator.GetLayerIndex("Layer Holster");
    }

    public void Holster()
    {
        holstering = true;
        SetHolstered(true);
    }

    public void Unholster()
    {
        SetHolstered(false);
        characterAnimator.Play("Unholster", layerHolster, 0f);
    }

    private void SetHolstered(bool value)
    {
        holstered = value;
        characterAnimator.SetBool("Holstered", holstered);
    }

    public void OnAnimationEndedHolster()
    {
        holstering = false;
    }
}