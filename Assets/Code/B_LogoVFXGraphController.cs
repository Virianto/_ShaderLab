using UnityEngine;
using UnityEngine.VFX;

/// <summary>
/// Modifies several properties from the VFX Graph of the object attached to this script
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
    /// Link values between exposed properties and self script configuration
    /// </summary>
    void Start()
    {
        _visualEffect.SetFloat("_lifeTime", _particlesLifetime);
    }

    #endregion
}
