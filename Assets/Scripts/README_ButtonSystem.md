# Interactive Button System Setup Guide

This system creates interactive buttons that players can activate by pressing 'E' when near them. Each level requires activating 3 buttons to complete, which then triggers a game show question.

## Components Created

### 1. **ButtonManager.cs**
- Manages the overall button system
- Spawns 3 buttons per level at random positions
- Tracks button activation states
- Triggers game show questions when level is complete

### 2. **InteractiveButton.cs** (Enhanced)
- Handles player interaction (E key press)
- Shows/hides floating 'E' prompt when player is nearby
- Toggles between activated/deactivated states
- Visual feedback through active/inactive signals

### 3. **EPromptUI.cs**
- Creates floating 'E' prompt above buttons
- Animates with floating motion
- Faces the camera for visibility

### 4. **GameShowManager.cs** (Enhanced)
- Integrates with button system
- Shows questions after level completion
- Manages game flow between button collection and quiz phases

## Setup Instructions

### Step 1: Create Button Prefab
1. Create a new GameObject and name it "InteractiveButton"
2. Add the `InteractiveButton` component
3. Create child GameObjects for:
   - `activeSinal` - Visual indicator when button is ON
   - `deactiveSignal` - Visual indicator when button is OFF
4. Assign these GameObjects in the InteractiveButton component
5. Set interaction range (default: 2f)
6. Save as Prefab in Assets/Prefabs/

### Step 2: Create E Prompt Prefab
1. Create a Canvas with World Space render mode
2. Add a Text (TextMeshPro) component showing "E"
3. Style the text (white, large, bold recommended)
4. Optionally add a background panel
5. Add the `EPromptUI` component to the root
6. Save as "EPrompt" prefab

### Step 3: Setup ButtonManager
1. Create an empty GameObject named "ButtonManager"
2. Add the `ButtonManager` component
3. Assign:
   - `buttonPrefab`: Your InteractiveButton prefab
   - `buttonsPerLevel`: 3 (default)
   - `positionManager`: Reference to your Positions component
   - `gameShowManager`: Reference to your GameShowManager

### Step 4: Setup Positions System
- Ensure your `Positions.cs` has populated position arrays
- The system will randomly select 3 positions per level

### Step 5: Setup Player Tag
- Ensure your player GameObject has the tag "Player"
- The buttons use this to detect the player

### Step 6: Configure Game Show Integration
- Your GameShowManager will automatically integrate
- Questions appear after completing each level
- Wrong answers restart the current level
- Correct answers advance to the next level

## How It Works

### Game Flow:
1. **Game Show Phase**:
   - Game starts with a question from the game show
   - Player selects an answer

2. **Answer Results**:
   - **Correct**: Another random question appears (continues quiz)
   - **Wrong**: Enemy encounter begins + Button collection phase starts

3. **Button Collection Phase** (after wrong answer):
   - 3 buttons spawn at random positions from `buttonPositions` array
   - Enemy sprites from the current question appear
   - Player moves around and presses 'E' near buttons
   - 'E' prompt appears when player is in range
   - Buttons toggle between active/inactive states

4. **Level Complete**:
   - When all 3 buttons are activated
   - Game show question appears again
   - Cycle repeats

### Visual Feedback:
- **E Prompt**: Floats above buttons when player is nearby
- **Button States**: Visual change between active/inactive
- **Debug Messages**: Console shows button states and level progress

## Customization Options

### InteractiveButton Settings:
- `interactionRange`: Distance for E prompt to appear
- `promptHeight`: Height of floating E prompt above button
- `ePromptPrefab`: Custom E prompt prefab

### ButtonManager Settings:
- `buttonsPerLevel`: Number of buttons per level (default: 3)
- Different button prefabs for variety
- Custom level progression logic

### EPromptUI Settings:
- `floatHeight`: Base height above button
- `floatSpeed`: Animation speed
- `floatRange`: How much the prompt bobs up/down

## Troubleshooting

### Common Issues:

1. **Buttons don't respond to E key**:
   - Check player has "Player" tag
   - Verify interaction range is sufficient

2. **E prompt doesn't appear**:
   - Ensure EPrompt prefab is assigned
   - Check Canvas render mode is World Space

3. **Level doesn't progress**:
   - Verify ButtonManager GameObject is named "ButtonManager"
   - Check GameShowManager references

4. **Buttons don't spawn**:
   - Ensure Positions component has valid position arrays
   - Check buttonPrefab assignment in ButtonManager

### Debug Commands:
- Check Console for button state messages
- Level progression messages
- Position availability warnings

## Integration Notes

- The system uses Unity's SendMessage for loose coupling
- No direct script references needed between components
- Easy to extend with additional button types
- Compatible with existing enemy and quiz systems
