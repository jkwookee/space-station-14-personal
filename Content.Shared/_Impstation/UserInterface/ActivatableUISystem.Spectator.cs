using Content.Shared.Ghost;

namespace Content.Shared.UserInterface;

public sealed partial class ActivatableUISystem : EntitySystem
{
    /// <summary>
    /// Returns true if it's safe for a non-admin observer to interact with a given UI.
    /// </summary>
    public bool CanSpectatorInteract(Entity<ActivatableUIComponent?> ui, EntityUid user)
    {
        if (!Resolve(ui, ref ui.Comp, false))
            return false;

        // Ghosts can't use single user UIs since they could then block a poor atmos tech from using their consoles
        return ui.Comp is { BlockSpectators: false, AdminOnly: false, SingleUser: false, InHandsOnly: false, RequiredItems: null }
               && HasComp<GhostComponent>(user);
    }

    public bool TrySpectatorInteract(EntityUid user, EntityUid? target)
    {
        if (target is not { } tar
            || !TryComp<ActivatableUIComponent>(tar, out var activatableUI)
            || activatableUI.VerbOnly
            || !CanSpectatorInteract((tar, activatableUI), user))
            return false;

        return InteractUI(user, tar, activatableUI);
    }
}
