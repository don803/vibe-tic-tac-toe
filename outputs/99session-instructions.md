# Session Instructions Log

## User instructions provided
- Read all files in the `prompts` folder and build an `AGENTS.md` file that matches the intent.
- Read the prompt and create the design plan prompt in `prompts/2026-01-04_073211-requirements.md`.
- Review the design prompt, then draft the design output in `outputs/`.
- Create the task list prompt and output.
- Process the tasks in `outputs/2tasks.md` in order; build between steps; fix errors and warnings before proceeding; if errors or warnings remain after three build attempts, stop and explain.
- Provide instructions to start from PowerShell 7 from `C:\`.
- Map the current WSL folder to its corresponding Windows PowerShell path.
- Run the tests.
- Provide the command to run the game in WSL.
- Correct the run command when executed from the wrong directory.
- Save the instructions given in this session in the `outputs` folder, including assistant text when the user responded with numbered answers.

## Assistant text referenced by numbered responses
### User response: "1"
Assistant prompt referenced:
1) Review `AGENTS.md` for alignment
2) Ask me to draft the first stage prompt/output

### User response: "1 then 2"
Assistant prompt referenced:
1) Review `prompts/2026-01-04_073211-design.md`
2) Ask me to draft the design output in `outputs/`

### User response: "2"
Assistant prompt referenced:
1) Review `prompts/2026-01-04_075500-tasks.md`
2) Review `outputs/2tasks.md`
3) Ask me to draft the implementation prompt/output
