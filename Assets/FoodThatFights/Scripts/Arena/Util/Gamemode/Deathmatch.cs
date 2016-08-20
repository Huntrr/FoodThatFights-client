public class Deathmatch : GameMode {

    public Deathmatch(LevelManager LM) : base(LM) {
        SHOW_SCORE = false;
        COUNT_DEAD_PLAYER_SCORES = false;
		TEAM_SCORING = false;
    }

    public override void OnPlayerDeath(PlayerController pc) {
        pc.GetPlayer().AddScore(-1);
    }
}