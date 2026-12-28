using Godot;

namespace WuppyGuard;

internal interface CompanionRig {
    bool Input(InputEvent evt);
    void CancelCowlick();
    void Draw(float dt,float time,float hit,float fall,float rise,float drowsy,float groundProgress,
        float block,float nod,float slump,bool dead,bool visible,bool rightSeat);
}
