using System;
using System.Linq;
using System.Reflection;
using Il2Cpp;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using MelonLoader;
using UnityEngine;
using static MelonLoader.Modules.MelonModule;

namespace RiddlerMod;

[RegisterTypeInIl2Cpp]
public class Nurse : Role
{
    Character chRef;
    private Il2CppSystem.Action action1;
    private Il2CppSystem.Action action2;
    private Il2CppSystem.Action action3;
    public override string Description
    {
        get
        {
            return "";
        }
    }
    public override ActedInfo GetInfo(Character charRef)
    {
        return new ActedInfo("", null);
    }
    public override ActedInfo GetBluffInfo(Character charRef)
    {
        return new ActedInfo("", null);
    }

    public override void Act(ETriggerPhase trigger, Character charRef)
    {
        if (trigger != ETriggerPhase.Day) return;
        chRef = charRef;
        CharacterPicker.Instance.StartPickCharacters(1, charRef);
        CharacterPicker.OnCharactersPicked += action1;
        CharacterPicker.OnStopPick += action2;
    }
    public override void BluffAct(ETriggerPhase trigger, Character charRef)
    {
        if (trigger != ETriggerPhase.Day) return;
        chRef = charRef;
        CharacterPicker.Instance.StartPickCharacters(1, charRef);
        CharacterPicker.OnCharactersPicked += action3;
        CharacterPicker.OnStopPick += action2;
    }
    private void CharacterPicked()
    {
        CharacterPicker.OnCharactersPicked -= action1;
        CharacterPicker.OnStopPick -= action2;

        Il2CppSystem.Collections.Generic.List<Character> chars = new Il2CppSystem.Collections.Generic.List<Character>();
        chars.Add(CharacterPicker.PickedCharacters[0]);
        bool isThereCure = false;
        Character c = chars[0];

        if (c.state == ECharacterState.Dead)
        {
            return;
        }
        
        List<ECharacterStatus> curable = new List<ECharacterStatus>();
        curable.Add(ECharacterStatus.Corrupted);
        curable.Add(ECharacterStatus.Silenced);
        curable.Add(Accused.accused);
        curable.Add(Confused.confused);
        curable.Add(SwappedAlignment.turnedEvil);
        curable.Add(Escaped.evilTurned);
        // Wingidon's mod
        curable.Add((ECharacterStatus)968); // Evil turned by Venelum and the likes
        curable.Add((ECharacterStatus)918919); // Hypnotised, by Iris
        curable.Add((ECharacterStatus)16118119); // Mutant Evil
        curable.Add((ECharacterStatus)1615919151); // Poisoned by Snake Charmer
        curable.Add((ECharacterStatus)2051879522); // Evil (Tergiversator)
        // Powerplay
        curable.Add((ECharacterStatus)195); // Dueled by Pirate
        curable.Add((ECharacterStatus)196); // Unknown Obstacle
        curable.Add((ECharacterStatus)199); // Hexed
        curable.Add((ECharacterStatus)200); // Starved
        curable.Add((ECharacterStatus)230); // Jinxed
        curable.Add((ECharacterStatus)231); // Poisoned (Powder maker)
        curable.Add((ECharacterStatus)255); // Hangman Target
        curable.Add((ECharacterStatus)260); // Mad
        curable.Add((ECharacterStatus)261); // Mad
        curable.Add((ECharacterStatus)270); // Scapegoat Sacrifice
        curable.Add((ECharacterStatus)291); // Roleblocked
        // Dupery Bluff
        curable.Add((ECharacterStatus)1853152120); // Recruited
        curable.Add((ECharacterStatus)1521932118); // Obscured

        bool sick = false;
        string add = "";
        foreach (Character cha in Gameplay.CurrentCharacters)
        {
            foreach (ECharacterStatus status in curable)
            {
                if (cha.statuses.Contains(status)) isThereCure = true;
            }
        }
        if (!isThereCure)
        {
            add = "\nThere are no curable characters";
        }
        foreach (ECharacterStatus status in curable)
        {
            if (c.statuses.Contains(status))
            {
                sick = true;
            }
        }
        if (sick)
        {
            foreach (ECharacterStatus stat in curable)
            {
                if (c.statuses.Contains(stat))
                {
                    c.statuses.statuses.Remove(stat);
                }
            }
            if (c.GetRegisterAlignment() == EAlignment.Evil)
            {
                c.KillByDemon(charRef);
                c.Reveal();
                c.onReveal.Invoke();
                c.RevealReal();
            }
            else
            {
                c.statuses.AddStatus(ECharacterStatus.HealthyBluff, charRef);
                if (c.bluff)
                {
                    if (c.bluff.picking)
                    {
                        c.pickableUses = 1;
                        c.pickable.SetActive(true);
                    }
                }
                else
                {
                    if (c.dataRef.picking)
                    {
                        c.pickableUses = 1;
                        c.pickable.SetActive(true);
                    }
                }
                c.RefreshCharacter();
                c.Act(ETriggerPhase.Day);
            }
            string inf = string.Format("I cured #{0}", c.id);
            if (c.GetRegisterAlignment() == EAlignment.Evil)
            {
                inf = string.Format("I \"cured\" #{0}", c.id);
            }
            onActed?.Invoke(new ActedInfo(inf, chars));
            return;
        }
        string info = string.Format("I couldn't cure #{0}{1}", CharacterPicker.PickedCharacters[0].id, add);
        onActed?.Invoke(new ActedInfo(info, chars));
    }
    private void CharacterPickedLiar()
    {

        CharacterPicker.OnCharactersPicked -= action3;
        CharacterPicker.OnStopPick -= action2;
        Il2CppSystem.Collections.Generic.List<Character> chars = new Il2CppSystem.Collections.Generic.List<Character>();
        chars.Add(CharacterPicker.PickedCharacters[0]);

        Character c = chars[0];

        if (c.state == ECharacterState.Dead)
        {
            return;
        }
        string info = string.Format("I couldn't cure #{0}", CharacterPicker.PickedCharacters[0].id);
        onActed?.Invoke(new ActedInfo(info, CharacterPicker.PickedCharacters));
    }
    private void StopPick()
    {
        CharacterPicker.OnCharactersPicked -= action1;
        CharacterPicker.OnStopPick -= action2;
        CharacterPicker.OnCharactersPicked -= action3;
    }
    public Nurse() : base(ClassInjector.DerivedConstructorPointer<Nurse>())
    {
        ClassInjector.DerivedConstructorBody((Il2CppObjectBase)this);
        action1 = new System.Action(CharacterPicked);
        action2 = new System.Action(StopPick);
        action3 = new System.Action(CharacterPickedLiar);
    }

    public Nurse(System.IntPtr ptr) : base(ptr)
    {
        action1 = new System.Action(CharacterPicked);
        action2 = new System.Action(StopPick);
        action3 = new System.Action(CharacterPickedLiar);
    }
}