using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.Rendering;
using RendererList = Il2CppSystem.Collections.Generic.List<UnityEngine.Renderer>;

namespace LowerTextureResolution.Client;

internal class Character
{
    private const int BodyPass = 2;
    private const int DarkPass = 3;
    private const int OwnSearchInterval = 10;

    private static readonly RendererList Found = new RendererList();

    private readonly Player _player;
    private readonly PlayerBody _body;
    private readonly int _bodyPass;
    private readonly List<Part> _bodyParts = new List<Part>();
    private readonly List<Part> _weaponParts = new List<Part>();
    private IntPtr _weapon;
    private SeveredPart _severed;

    public Character(Player player)
    {
        _player = player;
        _body = player.PlayerBody;
        _bodyPass = player.IsYourPlayer ? DarkPass : BodyPass;
    }

    public bool Dead { get; set; }

    public bool Exists
    {
        get { return _body != null; }
    }

    public void Update()
    {
        if (!Dead)
        {
            FindParts();
        }
        else if (_severed != null)
        {
            _severed.Update();
        }
    }

    public void Sever(Transform bone)
    {
        _severed = new SeveredPart(_body, bone);
    }

    public void Restore()
    {
        if (_severed != null)
        {
            _severed.Restore();
            _severed = null;
        }
    }

    public void FindParts()
    {
        if (Dead || _player == null || !Exists)
        {
            return;
        }

        Found.Clear();
        _body.GetRenderersNonAlloc(Found);
        _bodyParts.Clear();
        for (int i = 0; i < Found.Count; i++)
        {
            AddPart(_bodyParts, Found[i]);
        }

        _weaponParts.Clear();
        GameObject weapon = FindWeapon();
        _weapon = weapon == null ? IntPtr.Zero : weapon.Pointer;
        if (weapon == null)
        {
            return;
        }
        foreach (Renderer renderer in weapon.GetComponentsInChildren<Renderer>())
        {
            AddPart(_weaponParts, renderer);
        }
    }

    public void Draw(CommandBuffer buffer, Material paint)
    {
        if (NeedsSearch())
        {
            FindParts();
        }
        DrawParts(buffer, paint, _bodyParts, _bodyPass);
        DrawParts(buffer, paint, _weaponParts, DarkPass);
    }

    private bool NeedsSearch()
    {
        if (Dead || _player == null)
        {
            return false;
        }
        if (_player.IsYourPlayer && Time.frameCount % OwnSearchInterval == 0)
        {
            return true;
        }
        GameObject weapon = FindWeapon();
        return _weapon != (weapon == null ? IntPtr.Zero : weapon.Pointer);
    }

    private GameObject FindWeapon()
    {
        Player.AbstractHandsController hands = _player.HandsController;
        return hands == null ? null : hands.ControllerGameObject;
    }

    private static void AddPart(List<Part> parts, Renderer renderer)
    {
        if (renderer == null)
        {
            return;
        }
        if (renderer.TryCast<SkinnedMeshRenderer>() == null && renderer.TryCast<MeshRenderer>() == null)
        {
            return;
        }
        parts.Add(new Part(renderer, renderer.sharedMaterials.Length));
    }

    private static void DrawParts(CommandBuffer buffer, Material paint, List<Part> parts, int pass)
    {
        foreach (Part part in parts)
        {
            if (part.Renderer == null || !part.Renderer.isVisible)
            {
                continue;
            }
            for (int submesh = 0; submesh < part.Submeshes; submesh++)
            {
                buffer.DrawRenderer(part.Renderer, paint, submesh, pass);
            }
        }
    }

    private readonly struct Part
    {
        public readonly Renderer Renderer;
        public readonly int Submeshes;

        public Part(Renderer renderer, int submeshes)
        {
            Renderer = renderer;
            Submeshes = submeshes;
        }
    }
}
