##### 11/11/2026

&#x09;- Started the creation of the pages (static) from the storyboard

##### 13/11/2026

&#x09;- Finished the creation of every page (.xaml \& .xaml.css)

&#x09;- Started the creation of the content on the main page (list of ingredients)

##### 18/11/2026

&#x09;- Set up Shell navigation with tabs (Ingredients, Meals, Daily) and registered the NewIngredient route.

&#x09;- Continued the visual for the ingredient page

##### 20/11/2026

&#x09;- Wrote the models (Ingredient, Meal, MealItem) with computed values excluded from the JSON.

&#x09;- Wrote IDataService and JsonDataService (in-memory cache, lock, safe write via temp file, rule: an ingredient used in a meal can’t be deleted). Tested persistence.

&#x09;- Built the new ingredient form with MVVM (CommunityToolkit) and input validation.

&#x09;- Built the ingredients list: ViewModel, search filter, CollectionView, color badges via a converter.

##### 27/11/2026

&#x20; - Added swipe actions (Edit / Delete) on each row of the ingredients list, with edit.png and delete.png icons.

&#x20; - Implemented the delete feature: confirmation alert, then a refusal message listing the meals if the ingredient is used in one.

&#x20; - Wired the Edit and Delete swipe buttons to commands in IngredientsViewModel. Edit only showed a placeholder alert at this point.

&#x20; - Removed the unused DeleteIngredient page.

##### 02/12/2026

&#x20; - Reused the NewIngredient page for editing: Edit now navigates to it and passes the selected ingredient (IQueryAttributable).

&#x20; - The form fills in with the ingredient's values, and Save updates the existing ingredient instead of creating a new one.

&#x20; - Made the page title dynamic ("New Ingredient" / "Edit Ingredient").

&#x20; - Changed Ingredient to use observable properties so the list refreshes after an edit, and made Initials safe for short or empty names.

##### 04/12/2026

&#x20; - Started moving the ViewModel logic into the pages' code-behind.

&#x20; - MainPage: replaced bindings and commands with x:Name and event handlers (add button, search bar, edit/delete swipe items). Moved loading, the search filter, the ingredient count and the delete logic into MainPage.xaml.cs, then removed IngredientsViewModel.

&#x20; - NewIngredient: replaced bindings with x:Name and Clicked handlers. Moved the save and validation logic into OnSaveClicked, reading the Entry fields with null safety.

&#x20; - Implemented IQueryAttributable on the NewIngredient page for edit mode.

##### 05/12/2026

&#x20; - Finished the refactor: removed NewIngredientViewModel and its registration in MauiProgram.

&#x20; - Fixed the page header not switching to edit mode. The title and header labels now update once the ingredient is loaded.

&#x20; - Added a global.json to pin the .NET SDK version, because Visual Studio 2026 at home and Visual Studio 2022 at school were using different versions.

&#x20; - Fixed the Git repository after a PC crash and corrected the author email on my last commits.

##### 09/12/2026

&#x20; - Planned the meals feature from the CDC: Meals list, NewMeal form reused for editing, then DetailMeal.

&#x20; - Started the Meals page code-behind: injected IDataService, linked the CollectionView to an ObservableCollection and registered the page in MauiProgram.

&#x20; - Added OnAppearing with a try/catch that shows an alert if the meals can't be loaded.

&#x20; - Added LinkIngredients in JsonDataService: GetMealsAsync now reconnects each MealItem to its Ingredient, so the meal totals are no longer 0.

&#x20; - Tested with a meal added by hand in data.json.

##### 11/12/2026

&#x20; - Replaced the hardcoded meal rows in Meals.xaml with a CollectionView bound to the meals (name, total calories).

&#x20; - Added a Position property to Meal (not saved in the JSON) to show the meal number, formatted on two digits ("01").

&#x20; - Added the "most protein" card (manual max search with a guard clause when there are no meals) and the meal counter on the Meals page.

&#x20; - Built the NewMeal form layout: meal name, CollectionView of the meal's ingredients (quantity in grams and remove button), live total and save button.

&#x20; - Loaded the ingredient list in OnAppearing (with error handling) and created the Add, Remove and Save handlers.

##### 16/12/2026

&#x20; - Added UpdateTotal on the NewMeal page: the calories and proteins of the meal are recomputed after each change.

&#x20; - Implemented adding an ingredient to a meal: choice in an action sheet, quantity prompt, validation (1 to 2000 g) and guard clauses for each cancel case.

&#x20; - Implemented the remove button on each ingredient row of the meal form (the row's MealItem is read from the button's BindingContext).

&#x20; - Updated the total live when a quantity is changed (TextChanged); an empty or invalid quantity counts as 0 g so the total matches the screen.

##### 18/12/2026

&#x20; - Finished the save of a new meal: validation of the name (2 to 50 characters), of at least one ingredient and of each quantity (1 to 2000 g), then saving with error handling.

&#x20  - Improved the Meals list layout: separator line between meals and vertically centered position, name and arrow.

&#x20; - Added the swipe Edit and Delete buttons on the meals list.

&#x20; - Added the edit mode of the NewMeal page (pre-filled form through ApplyQueryAttributes).

&#x20; - Updated the save of a meal to replace the edited meal instead of creating a new one.

&#x20; - Made the Meal model observable so the meal list refreshes after an edit.

&#x20; - Added the deletion of a meal with a confirmation popup.

&#x20; - Started the DetailMeal page (route, navigation from the meals list and static layout).