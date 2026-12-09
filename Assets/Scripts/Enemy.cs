using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;
using System.Globalization;
using System.Collections;


public class Enemy : MonoBehaviour
{
    #region Variables

    [SerializeField] private Slider _healthBar;
    [SerializeField] private int _maxHealth;
    [SerializeField] private int _currentHealth;
    [SerializeField] private int _damage;
    [SerializeField] private Animator _anim;
    [SerializeField] private Canvas _canvas;
    [SerializeField] private bool _isHealing;
    [SerializeField] private bool _isDead = false;
    [SerializeField] private ParticleSystem[] _hitParticles;
    [SerializeField] private TMP_Text _damageText;
    [SerializeField] private TMP_Text _healingText;
    [SerializeField] private ParticleSystem _attackParticles;
    [SerializeField] private ParticleSystem _blastParticles;
    [SerializeField] private int _id;
    [SerializeField] private int _points;
    [SerializeField] private int _healAmount;
    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private AudioClip _attackClip;
    [SerializeField] private AudioClip _castClip;
    private WaitForSeconds _enemyWait, _halfSecond, _bossWait, _delay;

    public static event Action<Enemy, int> OnEnemyDeath;
    public static event Action<int> OnEnemyHeal;

    #endregion

    #region Init

    // Start is called before the first frame update
    void Start()
    {
        _currentHealth = _maxHealth;
        _healthBar.value = _currentHealth;

        _canvas.worldCamera = Camera.main;

        _enemyWait = new WaitForSeconds(1f);
        _halfSecond = new WaitForSeconds(0.5f);
        _bossWait = new WaitForSeconds(1.5f);
        _delay = new WaitForSeconds(0.2f);

        if (_audioManager == null)
            _audioManager = FindFirstObjectByType<AudioManager>();

        MathManager.OnEnemyDamage += MathManager_OnEnemyDamage;
        MathManager.OnRoundStart += MathManager_OnRoundStart;
        Player.OnGameOver += Player_OnGameOver;

        OnEnemyHeal += Enemy_OnEnemyHeal;
    }

    private void OnDisable()
    {
        MathManager.OnEnemyDamage -= MathManager_OnEnemyDamage;
        MathManager.OnRoundStart -= MathManager_OnRoundStart;
        Player.OnGameOver -= Player_OnGameOver;
        OnEnemyHeal -= Enemy_OnEnemyHeal;
    }

    #endregion

    #region Events

    private void MathManager_OnRoundStart()
    {
        Destroy(this.gameObject);
    }

    private void Enemy_OnEnemyHeal(int healAmount)
    {
        if (!_isDead)
        {
            _currentHealth += healAmount;

            if (_currentHealth > _maxHealth)
                _currentHealth = _maxHealth;

            _healthBar.value = _currentHealth;

            _healingText.text = healAmount.ToString("N0", CultureInfo.InvariantCulture);
            _healingText.gameObject.SetActive(true);
            _hitParticles[3].gameObject.SetActive(true);

            Invoke("DisableHealthVFX", 1f);
        }
    }

    private void Player_OnGameOver()
    {
        if (!_isDead)
            _anim.SetTrigger("Victory");
    }

    private void MathManager_OnEnemyDamage(int damage, int id)
    {
        if (!_isDead)
        {
            Damage(damage, id);
        }
    }

    #endregion

    #region Public Methods

    public (int damage, int id) GetDamage()
    {
        if (!_isDead)
        {
            if (_isHealing)
            {
                int healAmount = _healAmount + UnityEngine.Random.Range(1, 100);

                OnEnemyHeal?.Invoke(healAmount);
            }
            else
                _audioManager.PlayButtonFX(_castClip);

            Attack();

            return (_damage, _id);
        }
        else
            return (0, 0);
    }

    public void Damage(int damageAmount, int id)
    {
        if (damageAmount == 0)
            return;

        _currentHealth -= damageAmount;
        _healthBar.value = _currentHealth;

        _hitParticles[id].Play();

        _damageText.text = damageAmount.ToString("N0", CultureInfo.InvariantCulture);
        _damageText.gameObject.SetActive(true);

        if (_currentHealth <= 0)
        {
            _isDead = true;
            _anim.SetTrigger("Dead");

            OnEnemyDeath?.Invoke(this, _points);
        }
        else
        {
            _anim.SetTrigger("Hit");
        }
    }

    public void Attack()
    {
        if (_isHealing)
        {
            _attackParticles.Play();
        }
        else
            _attackParticles.gameObject.SetActive(true);
        
        _anim.SetTrigger("Attack");
        _audioManager.PlayButtonFX(_castClip);

        if (_id == 3)
        {
            StartCoroutine(BossBlastRoutine());
        }
        else
            StartCoroutine(BlastRoutine());
    }

    #endregion

    #region Coroutines

    private IEnumerator BlastRoutine()
    {
        yield return _enemyWait;

        if (!_isHealing)
        {
            _attackParticles.gameObject.SetActive(false);
        }

        _blastParticles.Play();
        _audioManager.PlayButtonFX(_attackClip);

        yield return _delay;
    }

    private IEnumerator BossBlastRoutine()
    {
        yield return _bossWait;

        _blastParticles.Play();

        yield return _halfSecond;

        _audioManager.PlayButtonFX(_attackClip);

        _attackParticles.gameObject.SetActive(false);

        yield return _delay;
    }

    #endregion

    private void DisableHealthVFX()
    {
        _hitParticles[3].gameObject.SetActive(false);
    }
}
