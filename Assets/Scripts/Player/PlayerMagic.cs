using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMagic : MonoBehaviour
{
    [SerializeField] GameObject _spellOrb;
    [SerializeField] Transform _cameraTransform;
    internal void OnMagic(InputAction.CallbackContext context)
    {
        UseSpell();
    }

    private void UseSpell()
    {
        Instantiate(_spellOrb, _cameraTransform.position, Quaternion.identity);
        Spell spell = _spellOrb.GetComponent<Spell>();
        spell.Velocity = _cameraTransform.forward; 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
