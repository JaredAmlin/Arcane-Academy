using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
using TMPro;
using System.Globalization;

public class Player : MonoBehaviour
{
    #region Variables

    [SerializeField] private int _maxHealth;
    [SerializeField] private int _currentHealth;
    [SerializeField] private Animator _anim;
    [SerializeField] private int _damage;
    [SerializeField] private Slider _healthBar;
    [SerializeField] private bool _isHealing;
    [SerializeField] private bool _isHero;
    [SerializeField] private int _healPower = 20;
    [SerializeField] private GameObject _healthBarParent;
    [SerializeField] private ParticleSystem[] _magicParticles;
    [SerializeField] private ParticleSystem[] _blastParticles;
    [SerializeField] private GameObject _lightningParent;
    [SerializeField] private Animator _lightAnim;
    [SerializeField] private int _id;
    [SerializeField] private TMP_Text _damageText;
    [SerializeField] private TMP_Text _healingText;
    [SerializeField] private GameObject _healingParticles;
    [SerializeField] private ParticleSystem[] _hitVFX;
    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private AudioClip _attackClip;
    [SerializeField] private AudioClip _castClip;

    [SerializeField] private bool _isDead = false;
    private WaitForSeconds _attackWait, _delay;

    public static event Action OnGameOver;
    public static event Action<int> OnAllyHeal;
    public static event Action<Player> OnPlayerDeath;

    #endregion

    #region Init, OnDisable

    private void OnEnable()
    {
        MathManager.OnPlayerDamage += MathManager_OnPlayerDamage;
        MathManager.OnRoundClear += MathManager_OnRoundClear;
        MathManager.OnGameWin += MathManager_OnGameWin;
        MathManager.OnRoundStart += MathManager_OnRoundStart;

        OnAllyHeal += Player_OnAllyHeal;

        _attackWait = new WaitForSeconds(1f);
        _delay = new WaitForSeconds(0.2f);

        _currentHealth = _maxHealth;
        _healthBar.value = _currentHealth;
    }

    private void OnDisable()
    {
        MathManager.OnPlayerDamage -= MathManager_OnPlayerDamage;
        MathManager.OnRoundClear -= MathManager_OnRoundClear;
        MathManager.OnGameWin -= MathManager_OnGameWin;
        MathManager.OnRoundStart -= MathManager_OnRoundStart;

        OnAllyHeal -= Player_OnAllyHeal;
    }

    #endregion

    #region Events

    private void MathManager_OnRoundStart()
    {
        if (!_healthBarParent.gameObject.activeInHierarchy) //activate the player health bar
            _healthBarParent.gameObject.SetActive(true);

        //refresh health and animator to idle
        _isDead = false;
        _currentHealth = _maxHealth;
        _healthBar.value = _currentHealth;
        _anim.SetTrigger("Idle");
    }

    private void MathManager_OnGameWin()
    {
        if (!_isDead)
            _anim.SetTrigger("Victory");
    }

    private void MathManager_OnRoundClear()
    {
        if (!_isDead)
            _anim.SetTrigger("Victory");
    }

    private void Player_OnAllyHeal(int healAmount)
    {
        if (!_isDead)
        {
            _currentHealth += healAmount;

            if (_currentHealth > _maxHealth)
                _currentHealth = _maxHealth;

            _healthBar.value = _currentHealth;

            _healingText.text = healAmount.ToString("N0", CultureInfo.InvariantCulture);
            _healingText.gameObject.SetActive(true);
            _healingParticles.SetActive(true);

            Invoke("DisableHealthVFX", 1f);
        }
    }

    private void MathManager_OnPlayerDamage(int damage, int id)
    {
        if (!_isDead)
            Damage(damage, id);
    }

    #endregion

    #region Public Methods

    public (int damage, int id) DamageAmount()
    {
        if (!_isDead)
        {
            Attack();

            if (_isHealing)
            {
                int healAmount = _healPower + UnityEngine.Random.Range(1, 100);

                OnAllyHeal?.Invoke(healAmount);
            }

            return (_damage, _id);
        }
        else
            return (0, 0);
    }

    public void Damage(int damageAmount, int id)
    {
        _currentHealth -= damageAmount;
        _healthBar.value = _currentHealth;

        _hitVFX[id].Play();

        _damageText.text = damageAmount.ToString("N0", CultureInfo.InvariantCulture);
        _damageText.gameObject.SetActive(true);

        if (_currentHealth <= 0)
        {
            _isDead = true;

            _anim.SetTrigger("Death");

            if (_isHero)
            {
                //need to check if main player is dead. 
                OnGameOver?.Invoke();
            }
            else
                OnPlayerDeath?.Invoke(this);
        }
        else
        {
            _anim.SetTrigger("Hit");
        }
    }

    public void Attack()
    {
        _lightAnim.SetTrigger("Light");

        if (_isHero)
        {
            foreach (ParticleSystem particles in _magicParticles)
                particles.Play();
        }
        else
            _magicParticles[0].gameObject.SetActive(true);

        _anim.SetTrigger("Attack");
        _audioManager.PlayButtonFX(_castClip);

        StartCoroutine(BlastRoutine());
    }



    #endregion

    #region Coroutines

    private IEnumerator BlastRoutine()
    {
        yield return _attackWait;

        _audioManager.PlayButtonFX(_attackClip);

        if (!_isHero)
        {
            _magicParticles[0].gameObject.SetActive(false);

            foreach (ParticleSystem particles in _blastParticles)
                particles.Play();
        }
        else
            _lightningParent.SetActive(true);

        yield return _delay;

        if (_isHero)
            _lightningParent.SetActive(false);
    }

    #endregion

    private void DisableHealthVFX()
    {
        _healingParticles.SetActive(false);
    }
}
