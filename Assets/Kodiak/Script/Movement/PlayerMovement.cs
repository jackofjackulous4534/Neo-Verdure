using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Main Movement")]
    [SerializeField] float _runSpeed = 8;
    [SerializeField] float _walkSpeed = 5;

    [Header("Sprint")]
    [Tooltip("1 stamina = 1 second of sprinting")]
    [SerializeField] float _maxStamina = 10f;
    public float MaxStamina
    {
        get => _maxStamina;
        set
        {
            _maxStamina = value;
            StaminaMaxChanged?.Invoke(_staminaCurrent, _maxStamina);
        }
    }
    [SerializeField] float _minStaminaToStartSprinting = 0.5f;
    [Tooltip("Stamina regen per second.")]
    [SerializeField] float _staminaRegen = 1f;
    [Tooltip("Time in seconds.")]
    [SerializeField] float _staminaRegenDelay = 0.5f;
    private float _staminaRegenStart;

    [Header("Movement Effects")]
    public float speedMulti = 1f;
    [SerializeField] float _slowedEffect = 0.7f;
    public bool slowed;

    private bool _sprinting = false;
    private float _staminaCurrent;

    public event Action<float> StaminaChanged;
    public event Action<float, float> StaminaMaxChanged;

    private float _MoveSpeed { get { if (_sprinting) return _runSpeed; else return _walkSpeed; } }
    private Vector2 _movement;

    private Rigidbody2D _rb;
    [SerializeField] playerStats _playerStats;
    [SerializeField] DefaultStats _defaultStats;
    [SerializeField] Animator _anim;

    public void Awake()
    {
        Time.timeScale = 1f;
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        slowed = false;
        _staminaCurrent = _maxStamina;
        StaminaMaxChanged?.Invoke(_staminaCurrent, _maxStamina);
    }

    #region Stat saving and loading.
    public void ResetStats()
    {
        if (_playerStats != null)
        {
            speedMulti = _playerStats.speedMulti;
        }
    }
    public void Load()
    {
        if (_playerStats != null)
        {
            speedMulti = _playerStats.speedMulti;
        }
    }
    public void Save()
    {
        _playerStats.speedMulti = speedMulti;
    }
    #endregion

    public void UpdateSpeed()
    {
        // moves the player based on the movement Vector2
        if (slowed)
        {
            _rb.linearVelocity = _movement * _MoveSpeed * _slowedEffect * speedMulti;
        }
        else if (!slowed)
        {
            _rb.linearVelocity = _movement * _MoveSpeed * speedMulti;
        }
    }

    private void StartSprinting()
    {
        if (!(_staminaCurrent > _minStaminaToStartSprinting) || _sprinting) return;
        _sprinting = true;
    }
    private void StopSprinting()
    {
        if (!_sprinting) return;
        _sprinting = false;
        _staminaRegenStart = Time.time;
    }

    private void FixedUpdate()
    {
        if (_sprinting)
        {
            _staminaCurrent = Mathf.Max(_staminaCurrent - Time.fixedDeltaTime, 0f);
        }
        else
        {
            if (CustomUtilities.HasTimeElapsed(_staminaRegenStart, _staminaRegenDelay))
            {
                _staminaCurrent = Mathf.Min(_staminaCurrent + _staminaRegen * Time.fixedDeltaTime, _maxStamina);
            }
        }
        StaminaChanged?.Invoke(_staminaCurrent);
        if (_staminaCurrent <= 0f && _sprinting)
        {
            StopSprinting();
        }

        UpdateSpeed();
    }

    public void Move(InputAction.CallbackContext ctx)
    {
        // updates movement vector based on WASD
        _movement = ctx.ReadValue<Vector2>();
        if (_movement != Vector2.zero)
        {
            _anim.SetFloat("Speed", _MoveSpeed);
        } else
        {
            _anim.SetFloat("Speed", 0);
        }
    }
    public void Run(InputAction.CallbackContext ctx)
    {
        // Checks when shift is pressed and unpressed
        if (ctx.started)
        {
            StartSprinting();
        } else if (ctx.canceled)
        {
            StopSprinting();
        }
    }
}
