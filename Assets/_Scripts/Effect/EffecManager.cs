using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffecManager : MonoBehaviour
{
    public static EffecManager Instance;
    private Dictionary<string, IEffect> effects = new Dictionary<string, IEffect>();

    private void Awake()
    {
        Instance = this;
        LoadEffect();
    }

    private void LoadEffect()
    {
        foreach (Transform child in transform)
        {
            IEffect effect = child.GetComponent<IEffect>();
            if(effect != null)
            {
                child.gameObject.SetActive(false);
                effects[child.name] = effect;
            }
        }
    }

    public void PlayEffect(string name, Vector3 position, Quaternion rotation)
    {
        if (effects.TryGetValue(name, out IEffect effect))
        {
            effect.Spawn(position, rotation);
        }
        else
        {
            Debug.Log("Effect Null");
        }
    }
}
