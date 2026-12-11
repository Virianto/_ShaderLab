using UnityEngine;
using UnityEngine.VFX;

/// <summary>
/// Modifies several PROPERTIES from the VFX Graph of the object attached to this script
/// </summary>
public class B_LogoVFXGraphController : MonoBehaviour
{
    #region ATTRIBUTES

    [Header("EDITABLE VALUES")]

    [SerializeField]
    [Range(0, 10)]
    float _particlesLifetime = 4;

    [SerializeField]
    [Range(0, 10)]
    float _turbulenceIntensity = 1;

    [SerializeField]
    [Range(0, 10)]
    float _turbulenceFrequency = 1;

    VisualEffect _visualEffect;

    #endregion

    #region METHODS

    /// <summary>
    /// Get the reference to the component whenever this GO is re/activated
    /// </summary>
    void OnEnable()
    {
        _visualEffect = GetComponent<VisualEffect>();
    }

    /// <summary>
    /// Link values between exposed PROPERTIES and self script configuration
    /// </summary>
    void Start()
    {        
        _visualEffect.SetFloat("_lifeTime", _particlesLifetime);        
    }

    void Update()
    {
        _turbulenceIntensity = Mathf.Clamp(_turbulenceIntensity - Time.deltaTime, 0, 10);
        //_turbulenceFrequency = Mathf.Clamp(_turbulenceFrequency - Time.deltaTime, 0, 10);

        _visualEffect.SetFloat("_turbulenceIntensity", _turbulenceIntensity);
        _visualEffect.SetFloat("_turbulenceFrequency", _turbulenceFrequency);
    }

    #endregion
}
