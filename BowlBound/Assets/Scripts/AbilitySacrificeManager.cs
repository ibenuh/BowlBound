
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum PlayerAbility
{
    MoveLeft,
    MoveRight,
    Jump,
    DoubleJump,
    Crawl,
    Claw
}

public class AbilitySacrificeManager : MonoBehaviour
{
    [Header("Abilities Introduced In This Level")]
    [SerializeField] private bool introduceMoveLeft = true;
    [SerializeField] private bool introduceMoveRight = true;
    [SerializeField] private bool introduceJump = false;
    [SerializeField] private bool introduceDoubleJump = false;
    [SerializeField] private bool introduceCrawl = false;
    [SerializeField] private bool introduceClaw = false;

    [SerializeField] private InGameHUD inGameHUD;

    private readonly HashSet<PlayerAbility> sacrificedAbilities =
        new HashSet<PlayerAbility>();

    private readonly List<PlayerAbility> availableChoices =
        new List<PlayerAbility>();

    private PlayerMovement playerMovement;
    private FoodBowlCheckpoint activeCheckpoint;

    private bool menuOpen;
    private bool confirming;
    private int selectedIndex;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    public bool CanUse(PlayerAbility ability)
    {
        return IsIntroduced(ability) &&
               !sacrificedAbilities.Contains(ability);
    }

    public bool IsSacrificed(PlayerAbility ability)
    {
        return sacrificedAbilities.Contains(ability);
    }

    private bool IsIntroduced(PlayerAbility ability)
    {
        switch (ability)
        {
            case PlayerAbility.MoveLeft:
                return introduceMoveLeft;

            case PlayerAbility.MoveRight:
                return introduceMoveRight;

            case PlayerAbility.Jump:
                return introduceJump;

            case PlayerAbility.DoubleJump:
                return introduceDoubleJump;

            case PlayerAbility.Crawl:
                return introduceCrawl;

            case PlayerAbility.Claw:
                return introduceClaw;
        }

        return false;
    }

    public void OpenSelection(FoodBowlCheckpoint checkpoint)
    {
        if (menuOpen)
            return;

        availableChoices.Clear();

        foreach (PlayerAbility ability in
                 System.Enum.GetValues(typeof(PlayerAbility)))
        {
            if (!IsIntroduced(ability) || IsSacrificed(ability))
                continue;

            if (ability == PlayerAbility.DoubleJump &&
                !CanUse(PlayerAbility.Jump))
                continue;

            availableChoices.Add(ability);
        }

        if (availableChoices.Count == 0)
        {
            Debug.Log("No available abilities to sacrifice.");
            return;
        }

        activeCheckpoint = checkpoint;
        selectedIndex = 0;
        confirming = false;
        menuOpen = true;

        // Tambahkan baris ini:
        GameManager.Instance?.SetGameState(GameState.SacrificeSelection);
    }

    private void Update()
    {
        if (!menuOpen || Keyboard.current == null)
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (confirming)
                confirming = false;
            else
                CloseMenu();

            return;
        }

        if (confirming)
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame ||
                Keyboard.current.numpadEnterKey.wasPressedThisFrame)
            {
                ConfirmSacrifice();
            }

            return;
        }

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame ||
            Keyboard.current.dKey.wasPressedThisFrame)
        {
            selectedIndex =
                (selectedIndex + 1) % availableChoices.Count;
        }

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame ||
            Keyboard.current.aKey.wasPressedThisFrame)
        {
            selectedIndex =
                (selectedIndex - 1 + availableChoices.Count) %
                availableChoices.Count;
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame ||
            Keyboard.current.numpadEnterKey.wasPressedThisFrame)
        {
            confirming = true;
        }
    }

    private void OnGUI()
    {
        if (!menuOpen)
            return;

        float panelWidth = Mathf.Min(Screen.width * 0.8f, 850f);
        float panelHeight = 260f;

        Rect panel = new Rect(
            (Screen.width - panelWidth) / 2f,
            (Screen.height - panelHeight) / 2f,
            panelWidth,
            panelHeight
        );

        GUILayout.BeginArea(panel, GUI.skin.box);
        GUILayout.Space(12);

        if (!confirming)
        {
            GUILayout.Label("FOOD BOWL");
            GUILayout.Label("Pilih ability yang ingin kamu korbankan.");

            GUILayout.Space(15);
            GUILayout.BeginHorizontal();

            for (int i = 0; i < availableChoices.Count; i++)
            {
                PlayerAbility ability = availableChoices[i];

                string label = GetAbilityName(ability);

                if (i == selectedIndex)
                    label = "> " + label + " <";

                if (GUILayout.Button(label, GUILayout.Height(65)))
                    selectedIndex = i;
            }

            GUILayout.EndHorizontal();
            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Pilih dan Lanjutkan", GUILayout.Height(35)))
                confirming = true;

            if (GUILayout.Button("Tutup Menu"))
                CloseMenu();
        }
        else
        {
            GUILayout.Label("KONFIRMASI SACRIFICE");
            GUILayout.Space(15);

            GUILayout.Label(
                "Korbankan " +
                GetAbilityName(availableChoices[selectedIndex]) +
                " sampai level selesai?"
            );

            GUILayout.FlexibleSpace();

            if (GUILayout.Button("Ya, Korbankan", GUILayout.Height(40)))
                ConfirmSacrifice();

            if (GUILayout.Button("Kembali"))
                confirming = false;
        }

        GUILayout.EndArea();
    }

    private string GetAbilityName(PlayerAbility ability)
    {
        switch (ability)
        {
            case PlayerAbility.MoveLeft:
                return "Move Left";

            case PlayerAbility.MoveRight:
                return "Move Right";

            case PlayerAbility.Jump:
                return "Jump";

            case PlayerAbility.DoubleJump:
                return "Double Jump";

            case PlayerAbility.Crawl:
                return "Crawl";

            case PlayerAbility.Claw:
                return "Claw";
        }

        return ability.ToString();
    }

        private void ConfirmSacrifice()
        {
            if (availableChoices.Count == 0)
                return;

            PlayerAbility selectedAbility = availableChoices[selectedIndex];
            FoodBowlCheckpoint checkpointToMark = activeCheckpoint;

            sacrificedAbilities.Add(selectedAbility);
            if (inGameHUD != null)
            inGameHUD.SetAbilitySacrificed(selectedAbility, true);
            Debug.Log("Sacrificed ability: " + selectedAbility);

            // Tutup menu dulu, baru tandai checkpoint (biar tidak menimpa pause Level Complete)
            CloseMenu();

            if (checkpointToMark != null)
                checkpointToMark.MarkUsed();

            if (playerMovement != null)
                playerMovement.RefreshAbilityState();
    }

    private void CloseMenu()
    {
        menuOpen = false;
        confirming = false;
        activeCheckpoint = null;

        GameManager.Instance?.SetGameState(GameState.Playing);
    }

    public void ResetForNextLevel()
    {
        sacrificedAbilities.Clear();
        CloseMenu();

        if (playerMovement != null)
            playerMovement.RefreshAbilityState(true);

        Debug.Log("All abilities restored for the next level.");
    }
}
