using Godot;
using System;
using System.Linq;
using System.Collections.Generic;

public partial class AudioPlayer : AudioStreamPlayer3D
{
	[Export] private AudioStream[] Musicas;
	
	private List<int> IndicesMusicas;
	private int MusicaAtual = 0;
	
	private List<int> GetShuffledIndices(int length)
	{
		GD.Randomize();
		List<int> indices = Enumerable.Range(0, Musicas.Length)
			.OrderBy(_ => GD.Randi())
			.ToList();
		return indices;
	}

	private void PlaySong() {
		Stream = Musicas[IndicesMusicas[MusicaAtual]];
		Playing = true;
	}
	
	public override void _Ready()
	{
		IndicesMusicas = GetShuffledIndices(Musicas.Count());
		PlaySong();
	}

	public void OnMusicFinished() {
		MusicaAtual++;
		if(MusicaAtual >= IndicesMusicas.Count()) {
			MusicaAtual = 0;
		}
		PlaySong();
	}
}
