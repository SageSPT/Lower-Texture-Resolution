using System.Collections.Generic;
using EFT;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using Object = UnityEngine.Object;

namespace LowerTextureResolution.Client;

internal class SeveredPart
{
    private const float SettleTime = 5f;
    private const float CheckInterval = 1f;
    private const float StumpScale = 0.001f;

    private readonly PlayerBody _body;
    private readonly Transform _bone;
    private readonly Transform _stump;
    private readonly float _settled;
    private readonly List<CutSkin> _skins = new List<CutSkin>();
    private readonly List<Renderer> _hidden = new List<Renderer>();
    private float _nextCheck;

    public SeveredPart(PlayerBody body, Transform bone)
    {
        _body = body;
        _bone = bone;
        _settled = Time.time + SettleTime;

        _stump = new GameObject("Stump").transform;
        _stump.SetParent(bone.parent, false);
        _stump.localPosition = bone.localPosition;
        _stump.localRotation = bone.localRotation;
        _stump.localScale = Vector3.one * StumpScale;
        Cut();
    }

    public void Update()
    {
        ShowTakenItems();
        if (Time.time < _settled && Time.time >= _nextCheck && _body != null && _bone != null && _stump != null)
        {
            Cut();
        }
    }

    public void Restore()
    {
        foreach (CutSkin skin in _skins)
        {
            if (skin.Renderer != null && UsesStump(skin.Renderer.bones))
            {
                skin.Renderer.bones = skin.Bones;
            }
        }
        _skins.Clear();

        foreach (Renderer renderer in _hidden)
        {
            if (renderer != null)
            {
                renderer.forceRenderingOff = false;
            }
        }
        _hidden.Clear();

        if (_stump != null)
        {
            Object.Destroy(_stump.gameObject);
        }
    }

    private void Cut()
    {
        _nextCheck = Time.time + CheckInterval;
        foreach (Renderer renderer in _body.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer.transform.IsChildOf(_bone))
            {
                Hide(renderer);
                continue;
            }
            SkinnedMeshRenderer skin = renderer.TryCast<SkinnedMeshRenderer>();
            if (skin != null)
            {
                Cut(skin);
            }
        }
    }

    private void Cut(SkinnedMeshRenderer skin)
    {
        Il2CppReferenceArray<Transform> bones = skin.bones;
        bool changed = false;
        for (int i = 0; i < bones.Length; i++)
        {
            Transform bone = bones[i];
            if (bone != null && bone.IsChildOf(_bone))
            {
                bones[i] = _stump;
                changed = true;
            }
        }
        if (!changed)
        {
            return;
        }

        _skins.Add(new CutSkin(skin, skin.bones));
        skin.bones = bones;
    }

    private void Hide(Renderer renderer)
    {
        if (!renderer.forceRenderingOff)
        {
            renderer.forceRenderingOff = true;
            _hidden.Add(renderer);
        }
    }

    private void ShowTakenItems()
    {
        for (int i = _hidden.Count - 1; i >= 0; i--)
        {
            Renderer renderer = _hidden[i];
            if (renderer == null)
            {
                _hidden.RemoveAt(i);
                continue;
            }
            if (_bone == null || !renderer.transform.IsChildOf(_bone))
            {
                renderer.forceRenderingOff = false;
                _hidden.RemoveAt(i);
            }
        }
    }

    private bool UsesStump(Il2CppReferenceArray<Transform> bones)
    {
        for (int i = 0; i < bones.Length; i++)
        {
            if (_stump != null && bones[i] == _stump)
            {
                return true;
            }
        }
        return false;
    }

    private readonly struct CutSkin
    {
        public readonly SkinnedMeshRenderer Renderer;
        public readonly Il2CppReferenceArray<Transform> Bones;

        public CutSkin(SkinnedMeshRenderer renderer, Il2CppReferenceArray<Transform> bones)
        {
            Renderer = renderer;
            Bones = bones;
        }
    }
}
