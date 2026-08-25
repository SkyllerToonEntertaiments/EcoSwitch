using System.Linq;
using Godot;

public partial class Sswitch : CanvasLayer
{
    [Export] Menu menu;
    [Export] AudioStreamPlayer pressedSfx;
    [Export] Control Skill, Skill2, Skill3, Skill4; 

    public override void _Process(double delta)
    {
        Control[] skills = { Skill, Skill2, Skill3, Skill4 };

        for (int i = 0; i < skills.Length; i++)
        {
            int index = i + 1;

            bool visible = Globals.animal != index &&
                           !Globals.released &&
                           Globals.team.Contains(index) &&
                           Globals.animalslife[i] > 0;

            skills[i].Visible = visible;
        }
    }

    private void OnPauseGuiInput(InputEvent @event)
    {
        if ((@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed) ||
        (@event is InputEventScreenTouch touchEvent && touchEvent.Pressed)) menu.Reference();
    }

    private void HandleSkillInput(InputEvent @event, int skillNumber)
    {
        if (!Globals.forget && ((@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed) ||
        (@event is InputEventScreenTouch touchEvent && touchEvent.Pressed)))
        {
            if (Globals.begins == 9) Globals.begins = 10;

            if (Globals.animal != skillNumber)
            {
                if (Globals.sound) pressedSfx.Play();

                Globals.animal = skillNumber;
                Globals.transform = true;
            }
        }
    }

    private void OnSkillGuiInput(InputEvent @event) => HandleSkillInput(@event, 1);
    private void OnSkill2GuiInput(InputEvent @event) => HandleSkillInput(@event, 2);
    private void OnSkill3GuiInput(InputEvent @event) => HandleSkillInput(@event, 3);
    private void OnSkill4GuiInput(InputEvent @event) => HandleSkillInput(@event, 4);
}
