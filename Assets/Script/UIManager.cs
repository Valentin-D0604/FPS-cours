using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Serializable]
    public struct ImageEntry
    {
        public string key;
        public Sprite image;
    }

    [SerializeField] private List<ImageEntry> _imageList;
    [SerializeField] private Image _WeaponSprite;

    public void ChangeImage(string key)
    {
        Debug.Log(key);
        foreach (var image in _imageList)
        {
            Debug.Log(image.key);
            if (image.key == key) _WeaponSprite.sprite = image.image;
        }
    }

    void Update()
    {
        
    }
}
