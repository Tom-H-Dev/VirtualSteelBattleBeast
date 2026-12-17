using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float _maxHealth;
    public float _currentHealth;

    void Start()
    {
        SetHealth();
    }

    private void SetHealth()
    {
        _currentHealth = _maxHealth;
    }

    public void ChangeHealth(float l_dmg)
    {
        if (_currentHealth !< l_dmg)
        {
            _currentHealth -= l_dmg;
            //TODO: Change health icons
        }
        else
        {
            _currentHealth = 0;
            //die
        }
    }
}
