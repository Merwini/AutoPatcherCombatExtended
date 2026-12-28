using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using RimWorld;
using System.Reflection;

namespace nuff.AutoPatcherCombatExtended;

	public static class Listing_StandardExtensions
	{

		#region EnumLicense
		/*
		    Code used and modified from Compact Hediffs by PeteTimesSix, under MIT License

		    MIT License

			Copyright (c) 2020 PeteTimesSix

			Permission is hereby granted, free of charge, to any person obtaining a copy
			of this software and associated documentation files (the "Software"), to deal
			in the Software without restriction, including without limitation the rights
			to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
			copies of the Software, and to permit persons to whom the Software is
			furnished to do so, subject to the following conditions:

			The above copyright notice and this permission notice shall be included in all
			copies or substantial portions of the Software.

			THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
			IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
			FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
			AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
			LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
			OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
			SOFTWARE.
		 */

		#endregion

		public static float ButtonTextPadding = 5f;
		public static float AfterLabelMinGap = 10f;

		public static readonly Color SelectedButtonColor = new Color(.65f, 1f, .65f);

		public static void EnumSelector<T>(this Listing_Standard listing, ref T value, string label, string valueLabelPrefix, string valueTooltipPostfix = "_tooltip", string tooltip = null) where T : Enum
		{
			string[] names = Enum.GetNames(value.GetType());

			float lineHeight = Text.LineHeight;
			float labelWidth = Text.CalcSize(label).x + AfterLabelMinGap;

			var tempWidth = listing.ColumnWidth;

			float buttonsWidth = 0f;
			foreach (var name in names)
			{
				string text = (valueLabelPrefix + name).Translate();
				float width = Text.CalcSize(text).x + ButtonTextPadding * 2f;
				if (buttonsWidth < width)
					buttonsWidth = width;
			}

			bool fitsOnLabelRow = (((buttonsWidth * names.Length) + labelWidth) < tempWidth);
			float buttonsRectWidth = fitsOnLabelRow ?
				listing.ColumnWidth - (labelWidth) :
				listing.ColumnWidth;

			int rowNum = 0;
			int columnNum = 0;
			int maxColumnNum = 0;
			foreach (var name in names)
			{
				if ((columnNum + 1) * buttonsWidth > buttonsRectWidth)
				{
					columnNum = 0;
					rowNum++;
				}
				float x = (columnNum * buttonsWidth);
				float y = rowNum * lineHeight;
				columnNum++;
				if (rowNum == 0 && maxColumnNum < columnNum)
					maxColumnNum = columnNum;
			}
			rowNum++; //label row
			if (!fitsOnLabelRow)
				rowNum++;

			Rect wholeRect = listing.GetRect((float)rowNum * lineHeight);

			if (!tooltip.NullOrEmpty())
			{
				if (Mouse.IsOver(wholeRect))
				{
					Widgets.DrawHighlight(wholeRect);
				}
				TooltipHandler.TipRegion(wholeRect, tooltip);
			}

			Rect labelRect = wholeRect.TopPartPixels(lineHeight).LeftPartPixels(labelWidth);
			GUI.color = Color.white;
			Widgets.Label(labelRect, label);

			Rect buttonsRect = fitsOnLabelRow ?
				wholeRect.RightPartPixels(buttonsRectWidth) :
				wholeRect.BottomPartPixels(wholeRect.height - lineHeight);

			buttonsWidth = buttonsRectWidth / (float)maxColumnNum;

			rowNum = 0;
			columnNum = 0;
			foreach (var name in names)
			{
				if ((columnNum + 1) * buttonsWidth > buttonsRectWidth)
				{
					columnNum = 0;
					rowNum++;
				}
				float x = (columnNum * buttonsWidth);
				float y = rowNum * lineHeight;
				columnNum++;
				//string buttonText = (valueLabelPrefix + name).Translate(); //TODO translations?
				string buttonText = (valueLabelPrefix + name);
				var enumValue = (T)Enum.Parse(value.GetType(), name);
				GUI.color = value.Equals(enumValue) ? SelectedButtonColor : Color.white;
				var buttonRect = new Rect(buttonsRect.x + x, buttonsRect.y + y, buttonsWidth, lineHeight);
				if (valueTooltipPostfix != null)
					TooltipHandler.TipRegion(buttonRect, (valueLabelPrefix + name + valueTooltipPostfix).Translate());
				bool clicked = Widgets.ButtonText(buttonRect, buttonText);
				if (clicked)
					value = enumValue;
			}

			listing.Gap(listing.verticalSpacing);
			GUI.color = Color.white;
		}

		#region ListLicense
		/*
		 * Code used and modified from Minify Everything by erdelf, under MIT License

			MIT License

			Copyright (c) 2017

			Permission is hereby granted, free of charge, to any person obtaining a copy
			of this software and associated documentation files (the "Software"), to deal
			in the Software without restriction, including without limitation the rights
			to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
			copies of the Software, and to permit persons to whom the Software is
			furnished to do so, subject to the following conditions:

			The above copyright notice and this permission notice shall be included in all
			copies or substantial portions of the Software.

			THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
			IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
			FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
			AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
			LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
			OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
			SOFTWARE.
		 */
		#endregion
		public static void ListControlMods(this Listing_Standard listingStandard, Rect inRect, ref List<ModContentPack> leftList, ref List<ModContentPack> rightList,
										ref string searchTerm, ref Vector2 leftScrollPosition, ref Vector2 rightScrollPosition, ref ModContentPack leftSelectedObject, ref ModContentPack rightSelectedObject,
										string columnLabel, float rectPCT)
		{
			string tempString = searchTerm;

			Rect listControlRect = new Rect(0, 0, inRect.width * 0.9f, inRect.height * rectPCT);
			listingStandard.BeginSection(inRect.height * rectPCT);
			Rect topRect = listControlRect.TopPart(pct: 0.05f / rectPCT);
			searchTerm = Widgets.TextField(rect: topRect.RightPart(pct: 0.95f).LeftPart(pct: 0.95f), text: searchTerm);
			float topPartF = 0.1f / rectPCT;
			Rect labelRect = listControlRect.TopPart(pct: topPartF).BottomHalf();
			Rect bottomRect = listControlRect.BottomPart(pct: 1 - topPartF);

			#region leftSide

			Rect leftRect = bottomRect.LeftHalf().RightPart(pct: 0.9f).LeftPart(pct: 0.9f);
			GUI.Box(leftRect, GUIContent.none, GUI.skin.box);
			GUI.BeginGroup(leftRect);
			List<ModContentPack> tempList2 = rightList;
			List<ModContentPack> tempList = leftList.Where(predicate: mcp => mcp.Name.ToLower().Contains(tempString.ToLower())
																		&& !tempList2.Contains(mcp)).ToList();
			float num = 3f;
			Widgets.BeginScrollView(outRect: leftRect.AtZero(), scrollPosition: ref leftScrollPosition,
									viewRect: new Rect(x: 0f, y: 0f, width: leftRect.width / 10 * 9, height: tempList.Count * 32f));
			if (!tempList.NullOrEmpty())
			{
				foreach (ModContentPack mcp in tempList)
				{
					Rect rowRect = new Rect(x: 5, y: num, width: leftRect.width - 6, height: 30);
					Widgets.DrawHighlightIfMouseover(rect: rowRect);
					if (mcp == leftSelectedObject)
						Widgets.DrawHighlightSelected(rect: rowRect);
					Widgets.Label(rect: rowRect, label: mcp.Name);
					if (Widgets.ButtonInvisible(butRect: rowRect))
						leftSelectedObject = mcp;

					num += 32f;
				}
			}
			Widgets.EndScrollView();
			GUI.EndGroup();

			#endregion


			#region rightSide

			Widgets.Label(rect: labelRect.RightHalf().RightPart(pct: 0.9f), label: columnLabel);
			Rect rightRect = bottomRect.RightHalf().RightPart(pct: 0.9f).LeftPart(pct: 0.9f);
			GUI.Box(rightRect, GUIContent.none, GUI.skin.box);
			GUI.BeginGroup(rightRect);
			num = 6f;
			Widgets.BeginScrollView(outRect: rightRect.AtZero(), scrollPosition: ref rightScrollPosition,
									viewRect: new Rect(x: 0f, y: 0f, width: rightRect.width / 10 * 9, height: rightList.Count * 32f));
			if (!rightList.NullOrEmpty())
			{
				foreach (ModContentPack mcp in rightList.Where(predicate: mcp => (mcp.Name.Contains(value: tempString))))
				{
					Rect rowRect = new Rect(x: 5, y: num, width: leftRect.width - 6, height: 30);
					Widgets.DrawHighlightIfMouseover(rect: rowRect);
					if (mcp == rightSelectedObject)
						Widgets.DrawHighlightSelected(rect: rowRect);
					Widgets.Label(rect: rowRect, label: mcp.Name);
					if (Widgets.ButtonInvisible(butRect: rowRect))
						rightSelectedObject = mcp;

					num += 32f;
				}
			}
			Widgets.EndScrollView();
			GUI.EndGroup();

			#endregion


			#region buttons

			if (Widgets.ButtonImage(butRect: bottomRect.BottomPart(pct: 0.6f).TopPart(pct: 0.1f).RightPart(pct: 0.525f).LeftPart(pct: 0.1f), tex: TexUI.ArrowTexRight) &&
				leftSelectedObject != null)
			{
				rightList.Add(item: leftSelectedObject);
				APCESettings.modsByPackageId.Add(leftSelectedObject.PackageId);

				rightList = rightList.OrderBy(keySelector: mcp => mcp.Name).ToList();
				rightSelectedObject = leftSelectedObject;
				leftSelectedObject = null;
			}

			if (Widgets.ButtonImage(butRect: bottomRect.BottomPart(pct: 0.4f).TopPart(pct: 0.15f).RightPart(pct: 0.525f).LeftPart(pct: 0.1f), tex: TexUI.ArrowTexLeft) &&
				rightSelectedObject != null)
			{
				rightList.Remove(item: rightSelectedObject);
				leftSelectedObject = rightSelectedObject;
				APCESettings.modsByPackageId.Remove(leftSelectedObject.PackageId);
				rightSelectedObject = null;
			}
			#endregion


			listingStandard.EndSection(listingStandard);
		}


		public static void ListControlDefs(this Listing_Standard listingStandard, Rect inRect,
										ref string searchTerm, ref Vector2 leftScrollPosition, ref Vector2 rightScrollPosition, ref Def leftSelectedObject, ref Def rightSelectedObject,
										string columnLabel, float rectPCT, ModDataHolder modDataHolder)
		{
			string tempString = searchTerm;

			Rect listControlRect = new Rect(0, 0, inRect.width * 0.9f, inRect.height * rectPCT);
			listingStandard.BeginSection(inRect.height * rectPCT);
			Rect topRect = listControlRect.TopPart(pct: 0.05f / rectPCT);
			searchTerm = Widgets.TextField(rect: topRect.RightPart(pct: 0.95f).LeftPart(pct: 0.95f), text: searchTerm);
			float topPartF = 0.1f / rectPCT;
			Rect labelRect = listControlRect.TopPart(pct: topPartF).BottomHalf();
			Rect bottomRect = listControlRect.BottomPart(pct: 1 - topPartF);

			#region leftSide

			Rect leftRect = bottomRect.LeftHalf().RightPart(pct: 0.9f).LeftPart(pct: 0.9f);
			GUI.Box(leftRect, GUIContent.none, GUI.skin.box);
			GUI.BeginGroup(leftRect);
			List<Def> tempLeftList = modDataHolder.defsToPatch
				.Where(kvp => kvp.Value == APCEConstants.NeedsPatch.no && kvp.Key.label != null && kvp.Key.label.ToLower().Contains(tempString.ToLower()))
				.Select(kvp => kvp.Key)
				.OrderBy(def => def.label)
				.ToList();
			List<Def> tempRightList = modDataHolder.defsToPatch
				.Where(kvp => kvp.Value == APCEConstants.NeedsPatch.yes && kvp.Key.label != null && kvp.Key.label.ToLower().Contains(tempString.ToLower()))
				.Select(kvp => kvp.Key)
				.OrderBy(def => def.label)
				.ToList();
			float num = 3f;
			Widgets.BeginScrollView(outRect: leftRect.AtZero(), scrollPosition: ref leftScrollPosition,
									viewRect: new Rect(x: 0f, y: 0f, width: leftRect.width / 10 * 9, height: tempRightList.Count * 32f));
			if (!tempLeftList.NullOrEmpty())
			{
				foreach (Def def in tempLeftList)
				{
					Rect rowRect = new Rect(x: 5, y: num, width: leftRect.width - 6, height: 30);
					Widgets.DrawHighlightIfMouseover(rect: rowRect);
					if (def == leftSelectedObject)
						Widgets.DrawHighlightSelected(rect: rowRect);
					Widgets.Label(rect: rowRect, label: def.label + $" ({def.GetType().Name})");
					if (Widgets.ButtonInvisible(butRect: rowRect))
						leftSelectedObject = def;

					num += 32f;
				}
			}
			Widgets.EndScrollView();
			GUI.EndGroup();

			#endregion


			#region rightSide

			Widgets.Label(rect: labelRect.RightHalf().RightPart(pct: 0.9f), label: columnLabel);
			Rect rightRect = bottomRect.RightHalf().RightPart(pct: 0.9f).LeftPart(pct: 0.9f);
			GUI.Box(rightRect, GUIContent.none, GUI.skin.box);
			GUI.BeginGroup(rightRect);
			num = 6f;
			Widgets.BeginScrollView(outRect: rightRect.AtZero(), scrollPosition: ref rightScrollPosition,
									viewRect: new Rect(x: 0f, y: 0f, width: rightRect.width / 10 * 9, height: tempRightList.Count * 32f));
			if (!tempRightList.NullOrEmpty())
			{
				foreach (Def def in tempRightList)
				{
					Rect rowRect = new Rect(x: 5, y: num, width: leftRect.width - 6, height: 30);
					Widgets.DrawHighlightIfMouseover(rect: rowRect);
					if (def == rightSelectedObject)
						Widgets.DrawHighlightSelected(rect: rowRect);
					Widgets.Label(rect: rowRect, label: def.label + $" ({def.GetType().Name})");
					if (Widgets.ButtonInvisible(butRect: rowRect))
						rightSelectedObject = def;

					num += 32f;
				}
			}
			Widgets.EndScrollView();
			GUI.EndGroup();

			#endregion


			#region buttons

			if (Widgets.ButtonImage(butRect: bottomRect.BottomPart(pct: 0.6f).TopPart(pct: 0.1f).RightPart(pct: 0.525f).LeftPart(pct: 0.1f), tex: TexUI.ArrowTexRight) &&
				leftSelectedObject != null)
			{
				modDataHolder.defsToPatch[leftSelectedObject] = APCEConstants.NeedsPatch.yes;

				//rightList = rightList.OrderBy(keySelector: def => def.label).ToList();
				rightSelectedObject = leftSelectedObject;
				leftSelectedObject = null;
			}

			if (Widgets.ButtonImage(butRect: bottomRect.BottomPart(pct: 0.4f).TopPart(pct: 0.15f).RightPart(pct: 0.525f).LeftPart(pct: 0.1f), tex: TexUI.ArrowTexLeft) &&
				rightSelectedObject != null)
			{
				modDataHolder.defsToPatch[rightSelectedObject] = APCEConstants.NeedsPatch.no;
				//rightList.Remove(item: rightSelectedObject);
				leftSelectedObject = rightSelectedObject;
				rightSelectedObject = null;
			}
			#endregion


			listingStandard.EndSection(listingStandard);
		}

		/*
		public static void ListControlDynamic(this Listing_Standard listingStandard, Rect inRect, ref List<T> leftList, ref List<object> rightList,
								ref string searchTerm, ref Vector2 leftScrollPosition, ref Vector2 rightScrollPosition,
								ref dynamic leftSelectedObject, ref dynamic rightSelectedObject,
								string columnLabel, float rectPCT, string nameField, Delegate addDelegate = null, Delegate removeDelegate = null)
		{
			string tempString = searchTerm;

			Rect listControlRect = new Rect(0, 0, inRect.width * 0.9f, inRect.height * rectPCT);
			listingStandard.BeginSection(inRect.height * rectPCT);
			Rect topRect = listControlRect.TopPart(pct: 0.05f / rectPCT);
			searchTerm = Widgets.TextField(rect: topRect.RightPart(pct: 0.95f).LeftPart(pct: 0.95f), text: searchTerm);
			float topPartF = 0.1f / rectPCT;
			Rect labelRect = listControlRect.TopPart(pct: topPartF).BottomHalf();
			Rect bottomRect = listControlRect.BottomPart(pct: 1 - topPartF);

			#region leftSide

			Rect leftRect = bottomRect.LeftHalf().RightPart(pct: 0.9f).LeftPart(pct: 0.9f);
			GUI.BeginGroup(position: leftRect, style: new GUIStyle(other: GUI.skin.box));
			List<dynamic> tempList2 = rightList;
			List<dynamic> tempList = leftList.Where(mcp =>
			{
				var nameFieldInfo = mcp.GetType().GetField(nameField);
				if (nameFieldInfo == null)
				{
					return false;
				}
				string name = nameFieldInfo.GetValue(mcp) as string;
				return name != null && name.ToLower().Contains(tempString.ToLower()) && !tempList2.Contains(mcp);
			}).ToList();

			float num = 3f;
			Widgets.BeginScrollView(outRect: leftRect.AtZero(), scrollPosition: ref leftScrollPosition,
									viewRect: new Rect(x: 0f, y: 0f, width: leftRect.width / 10 * 9, height: tempList.Count * 32f));
			if (!tempList.NullOrEmpty())
			{
				foreach (dynamic mcp in tempList)
				{
					Rect rowRect = new Rect(x: 5, y: num, width: leftRect.width - 6, height: 30);
					Widgets.DrawHighlightIfMouseover(rect: rowRect);
					if (mcp == leftSelectedObject)
						Widgets.DrawHighlightSelected(rect: rowRect);

					var nameFieldInfo = mcp.GetType().GetField(nameField);
					string displayName = nameFieldInfo != null ? nameFieldInfo.GetValue(mcp) as string : "Unknown";
					Widgets.Label(rect: rowRect, label: displayName);
					if (Widgets.ButtonInvisible(butRect: rowRect))
						leftSelectedObject = mcp;

					num += 32f;
				}
			}
			Widgets.EndScrollView();
			GUI.EndGroup();

			#endregion


			#region rightSide

			Widgets.Label(rect: labelRect.RightHalf().RightPart(pct: 0.9f), label: columnLabel);
			Rect rightRect = bottomRect.RightHalf().RightPart(pct: 0.9f).LeftPart(pct: 0.9f);
			GUI.BeginGroup(position: rightRect, style: GUI.skin.box);
			num = 6f;
			Widgets.BeginScrollView(outRect: rightRect.AtZero(), scrollPosition: ref rightScrollPosition,
									viewRect: new Rect(x: 0f, y: 0f, width: rightRect.width / 10 * 9, height: rightList.Count * 32f));
			if (!rightList.NullOrEmpty())
			{
				foreach (dynamic mcp in rightList.Where(mcp =>
				{
					var nameFieldInfo = mcp.GetType().GetField(nameField);
					if (nameFieldInfo == null)
					{
						return false;
					}
					string name = nameFieldInfo.GetValue(mcp) as string;
					return name != null && name.Contains(tempString);
				}))
				{
					Rect rowRect = new Rect(x: 5, y: num, width: leftRect.width - 6, height: 30);
					Widgets.DrawHighlightIfMouseover(rect: rowRect);
					if (mcp == rightSelectedObject)
						Widgets.DrawHighlightSelected(rect: rowRect);

					var nameFieldInfo = mcp.GetType().GetField(nameField);
					string displayName = nameFieldInfo != null ? nameFieldInfo.GetValue(mcp) as string : "Unknown";
					Widgets.Label(rect: rowRect, label: displayName);
					if (Widgets.ButtonInvisible(butRect: rowRect))
						rightSelectedObject = mcp;

					num += 32f;
				}
			}
			Widgets.EndScrollView();
			GUI.EndGroup();

			#endregion


			#region buttons

			if (Widgets.ButtonImage(butRect: bottomRect.BottomPart(pct: 0.6f).TopPart(pct: 0.1f).RightPart(pct: 0.525f).LeftPart(pct: 0.1f), tex: TexUI.ArrowTexRight) &&
				leftSelectedObject != null)
			{
				rightList.Add(item: leftSelectedObject);
				if (addDelegate != null)
            {
					addDelegate.DynamicInvoke(leftSelectedObject);
            }

				rightList = rightList.OrderBy(mcp =>
				{
					var nameFieldInfo = mcp.GetType().GetField(nameField);
					return nameFieldInfo != null ? nameFieldInfo.GetValue(mcp) as string : "Unknown";
				}).ToList();
				rightSelectedObject = leftSelectedObject;
				leftSelectedObject = null;
			}

			if (Widgets.ButtonImage(butRect: bottomRect.BottomPart(pct: 0.4f).TopPart(pct: 0.15f).RightPart(pct: 0.525f).LeftPart(pct: 0.1f), tex: TexUI.ArrowTexLeft) &&
				rightSelectedObject != null)
			{
				rightList.Remove(item: rightSelectedObject);
				leftSelectedObject = rightSelectedObject;
				if (removeDelegate != null)
				{
					removeDelegate.DynamicInvoke(leftSelectedObject);
				}
				rightSelectedObject = null;
			}
			#endregion


			listingStandard.EndSection(listingStandard);
		}
		*/
	}