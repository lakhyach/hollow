using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Player))]
[DisallowMultipleComponent]

public class PlayerControl : MonoBehaviour
{
    #region Tooltip

    [Tooltip("MovementDetailsSO scriptable object containing movement details such as speed")]

    #endregion Tooltip

    [SerializeField] private MovementDetailsSO movementDetails;
    private Player player;
    private bool leftMouseDownPreviousFrame = false;
    private int currentWeaponIndex = 1;
    private float moveSpeed;
    private Coroutine playerRollCoroutine;
    private WaitForFixedUpdate waitForFixedUpdate;
    private float playerRollCooldownTimer = 0f;
    private bool isPlayerMovementDisabled = false;
    private MobileTouchControls mobileControls;
    private float mobileContextRefreshTimer;

    [HideInInspector] public bool isPlayerRolling = false;

    private void Awake()
    {
        player = GetComponent<Player>();
        moveSpeed = movementDetails.GetMoveSpeed();
    }

    private void Start()
    {
        waitForFixedUpdate = new WaitForFixedUpdate();
        SetStartingWeapon();
        SetPlayerAnimationSpeed();
        mobileControls = MobileTouchControls.CreateIfSupported();

    }

    private void SetStartingWeapon()
    {
        int index = 1;
        foreach (Weapon weapon in player.weaponList)
        {
            if (weapon.weaponDetails == player.playerDetails.startingWeapon)
            {
                SetWeaponByIndex(index);
                break;
            }
            index++;
        }
    }

    private void SetPlayerAnimationSpeed()
    {
        player.animator.speed = moveSpeed / Settings.baseSpeedForPlayerAnimations;
    }

    private void Update()
    {
        if (mobileControls != null)
        {
            MobileTouchControls.SetMapMode(GameManager.Instance != null && GameManager.Instance.gameState == GameState.dungeonOverviewMap);
            mobileControls.ReadTouches();
            if (mobileControls.PausePressed && GameManager.Instance != null)
            {
                GameManager.Instance.PauseGameMenu();
            }
            if (mobileControls.MapPressed && GameManager.Instance != null)
            {
                GameManager.Instance.ToggleDungeonMapFromTouch();
                MobileTouchControls.SetMapMode(GameManager.Instance.gameState == GameState.dungeonOverviewMap);
            }
            if (mobileControls.FullscreenPressed)
            {
                Screen.fullScreen = true;
                MobileTouchControls.RequestLandscape();
            }
        }
        if (isPlayerMovementDisabled)
            return;
        if (isPlayerRolling) return;
        RefreshMobileContextActions();
        MovementInput();
        WeaponInput();
        UseItemInput();
        PlayerRollCooldownTimer();
    }

    private void RefreshMobileContextActions()
    {
        if (mobileControls == null) return;
        mobileContextRefreshTimer -= Time.deltaTime;
        if (mobileContextRefreshTimer > 0f) return;
        mobileContextRefreshTimer = 0.2f;

        bool canUseNearby = false;
        Collider2D[] nearby = Physics2D.OverlapCircleAll(player.GetPlayerPosition(), 2f);
        for (int i = 0; i < nearby.Length; i++)
        {
            if (nearby[i].GetComponent<IUseable>() == null) continue;
            canUseNearby = true;
            break;
        }
        mobileControls.SetUseAvailable(canUseNearby);

        Weapon weapon = player.activeWeapon.GetCurrentWeapon();
        bool canReload = weapon != null && !weapon.isWeaponReloading &&
            weapon.weaponClipRemainingAmmo < weapon.weaponDetails.weaponClipAmmoCapacity &&
            (weapon.weaponRemainingAmmo >= weapon.weaponDetails.weaponClipAmmoCapacity || weapon.weaponDetails.hasInfiniteAmmo);
        mobileControls.SetReloadAvailable(canReload);
        mobileControls.SetWeaponCyclingAvailable(player.weaponList.Count > 1);
    }


    private void MovementInput()
    {
        float horizontalMovement = Input.GetAxisRaw("Horizontal");
        float verticalMovement = Input.GetAxisRaw("Vertical");
        bool rightMouseButtonDown = Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift) || Input.GetKeyDown(KeyCode.Space);

        if (mobileControls != null)
        {
            Vector2 touchMove = mobileControls.Move;
            if (touchMove.sqrMagnitude > 0.01f)
            {
                horizontalMovement = touchMove.x;
                verticalMovement = touchMove.y;
            }
            rightMouseButtonDown |= mobileControls.RollPressed;
            if (mobileControls.RollPressed && horizontalMovement == 0f && verticalMovement == 0f)
            {
                horizontalMovement = mobileControls.Aim.x;
                verticalMovement = mobileControls.Aim.y;
            }
        }

        Vector2 direction = new Vector2(horizontalMovement, verticalMovement);
        if (horizontalMovement != 0f && verticalMovement != 0f)
        {
            direction *= 0.7f;
        }

        if (direction != Vector2.zero)
        {
            if (!rightMouseButtonDown)
            {
                player.movementByVelocityEvent.CallMovementByVelocityEvent(direction, moveSpeed);
            }
            else if (playerRollCooldownTimer <= 0f)
            {
                PlayerRoll((Vector3)direction);
            }
        }
        else
        {
            player.idleEvent.CallIdleEvent();
        }
    }


    private void PlayerRoll(Vector3 direction)
    {
        playerRollCoroutine = StartCoroutine(PlayerRollRoutine(direction));
    }


    private IEnumerator PlayerRollRoutine(Vector3 direction)
    {
        float minDistance = 0.2f;
        isPlayerRolling = true;
        Vector3 targetPosition = player.transform.position + (Vector3)direction * movementDetails.rollDistance;
        while (Vector3.Distance(player.transform.position, targetPosition) > minDistance)
        {
            player.movementToPositionEvent.CallMovementToPositionEvent(targetPosition, player.transform.position, movementDetails.rollSpeed, direction, isPlayerRolling);
            yield return waitForFixedUpdate;

        }
        isPlayerRolling = false;
        playerRollCooldownTimer = movementDetails.rollCooldownTime;
        player.transform.position = targetPosition;
    }

    private void PlayerRollCooldownTimer()
    {
        if (playerRollCooldownTimer >= 0f)
        {
            playerRollCooldownTimer -= Time.deltaTime;
        }
    }


    private void WeaponInput()
    {
        Vector3 weaponDirection;
        float weaponAngleDegrees, playerAngleDegrees;
        AimDirection playerAimDirection;
        AimWeaponInput(out weaponDirection, out weaponAngleDegrees, out playerAngleDegrees, out playerAimDirection);
        FireWeaponInput(weaponDirection, weaponAngleDegrees, playerAngleDegrees, playerAimDirection);
        SwitchWeaponInput();
        ReloadWeaponInput();
    }

    private void AimWeaponInput(out Vector3 weaponDirection, out float weaponAngleDegrees, out float playerAngleDegrees, out AimDirection playerAimDirection)
    {
        Vector3 mouseWorldPosition;
        if (mobileControls != null && mobileControls.HasAim)
        {
            mouseWorldPosition = transform.position + (Vector3)(mobileControls.Aim.normalized * 8f);
        }
        else
        {
            mouseWorldPosition = HelperUtilities.GetMouseWorldPosition();
        }
        weaponDirection = (mouseWorldPosition - player.activeWeapon.GetShootPosition());
        Vector3 playerDirection = (mouseWorldPosition - transform.position);
        weaponAngleDegrees = HelperUtilities.GetAngleFromVector(weaponDirection);
        playerAngleDegrees = HelperUtilities.GetAngleFromVector(playerDirection);
        playerAimDirection = HelperUtilities.GetAimDirection(playerAngleDegrees);
        player.aimWeaponEvent.CallAimWeaponEvent(playerAimDirection, playerAngleDegrees, weaponAngleDegrees, weaponDirection);
    }

    private void FireWeaponInput(Vector3 weaponDirection, float weaponAngleDegrees, float playerAngleDegrees, AimDirection playerAimDirection)
    {
        // Mobile browsers synthesize mouse-down events from touch. Never let those
        // events turn a movement touch into fire; only the explicit right stick fires.
        bool firing = mobileControls != null ? mobileControls.FireHeld : Input.GetMouseButton(0);
        if (firing)
        {
            player.fireWeaponEvent.CallFireWeaponEvent(true, leftMouseDownPreviousFrame, playerAimDirection, playerAngleDegrees, weaponAngleDegrees, weaponDirection);
            leftMouseDownPreviousFrame = true;
        }
        else
        {
            leftMouseDownPreviousFrame = false;
        }
    }

    private void SwitchWeaponInput()
    {
        if (mobileControls != null)
        {
            if (mobileControls.NextWeaponPressed) NextWeapon();
            if (mobileControls.PreviousWeaponPressed) PreviousWeapon();
        }
        // if (Input.mouseScrollDelta.y < 0f){
        //     PreviousWeapon();
        // }

        // if (Input.mouseScrollDelta.y > 0f){
        //     NextWeapon();
        // }

        if (Input.GetKeyDown(KeyCode.Alpha1)){
            SetWeaponByIndex(1);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SetWeaponByIndex(2);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SetWeaponByIndex(3);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SetWeaponByIndex(4);
        }

        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SetWeaponByIndex(5);
        }

        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            SetWeaponByIndex(6);
        }

        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            SetWeaponByIndex(7);
        }

        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            SetWeaponByIndex(8);
        }

        if (Input.GetKeyDown(KeyCode.Alpha9))
        {
            SetWeaponByIndex(9);
        }

        if (Input.GetKeyDown(KeyCode.Alpha0))
        {
            SetWeaponByIndex(10);
        }

        if (Input.GetKeyDown(KeyCode.Minus))
        {
            SetCurrentWeaponToFirstInTheList();
        }

    }

    private void SetWeaponByIndex(int weaponIndex)
    {
        if (weaponIndex - 1 < player.weaponList.Count)
        {
            currentWeaponIndex = weaponIndex;
            player.setActiveWeaponEvent.CallSetActiveWeaponEvent(player.weaponList[weaponIndex - 1]);
        }
    }

    private void NextWeapon()
    {
        currentWeaponIndex++;
        if (currentWeaponIndex > player.weaponList.Count)
        {
            currentWeaponIndex = 1;
        }

        SetWeaponByIndex(currentWeaponIndex);

    }

    private void PreviousWeapon()
    {
        currentWeaponIndex--;
        if (currentWeaponIndex < 1)
        {
            currentWeaponIndex = player.weaponList.Count;
        }

        SetWeaponByIndex(currentWeaponIndex);
    }


    private void ReloadWeaponInput()
    {
        Weapon currentWeapon = player.activeWeapon.GetCurrentWeapon();
        if (currentWeapon.isWeaponReloading) return;
        if (currentWeapon.weaponRemainingAmmo < currentWeapon.weaponDetails.weaponClipAmmoCapacity && !currentWeapon.weaponDetails.hasInfiniteAmmo) return;
        if (currentWeapon.weaponClipRemainingAmmo == currentWeapon.weaponDetails.weaponClipAmmoCapacity) return;
        if (Input.GetKeyDown(KeyCode.R) || (mobileControls != null && mobileControls.ReloadPressed))
        {
            player.reloadWeaponEvent.CallReloadWeaponEvent(player.activeWeapon.GetCurrentWeapon(), 0);
        }
    }

    private void UseItemInput()
    {
        if (Input.GetKeyDown(KeyCode.E) || (mobileControls != null && mobileControls.UsePressed))
        {
            float useItemRadius = 2f;
            Collider2D[] collider2DArray = Physics2D.OverlapCircleAll(player.GetPlayerPosition(), useItemRadius);
            foreach (Collider2D collider2D in collider2DArray)
            {
                IUseable iUseable = collider2D.GetComponent<IUseable>();

                if (iUseable != null)
                {
                    iUseable.UseItem();
                }
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        StopPlayerRollRoutine();
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        StopPlayerRollRoutine();
    }

    private void StopPlayerRollRoutine()
    {
        if (playerRollCoroutine != null)
        {
            StopCoroutine(playerRollCoroutine);

            isPlayerRolling = false;
        }
    }

    public void EnablePlayer()
    {
        isPlayerMovementDisabled = false;
    }

    public void DisablePlayer()
    {
        isPlayerMovementDisabled = true;
        player.idleEvent.CallIdleEvent();
    }

    private void SetCurrentWeaponToFirstInTheList()
    {
        List<Weapon> tempWeaponList = new List<Weapon>();
        Weapon currentWeapon = player.weaponList[currentWeaponIndex - 1];
        currentWeapon.weaponListPosition = 1;
        tempWeaponList.Add(currentWeapon);
        int index = 2;
        foreach (Weapon weapon in player.weaponList)
        {
            if (weapon == currentWeapon) continue;
            tempWeaponList.Add(weapon);
            weapon.weaponListPosition = index;
            index++;
        }

        player.weaponList = tempWeaponList;
        currentWeaponIndex = 1;
        SetWeaponByIndex(currentWeaponIndex);
    }

    #region Validation

#if UNITY_EDITOR

    private void OnValidate()
    {
        HelperUtilities.ValidateCheckNullValue(this, nameof(movementDetails), movementDetails);
    }

#endif

    #endregion Validation
}
