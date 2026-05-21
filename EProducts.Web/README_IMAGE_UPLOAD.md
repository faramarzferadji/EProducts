# Image Upload Feature Documentation

## Overview
This feature allows you to upload product images directly from your computer or provide an image URL.

## Features

### ✨ What's New

1. **Upload from Computer**
   - Choose images directly from your PC
   - Supported formats: JPG, JPEG, PNG, GIF, WebP
   - Maximum file size: 5MB
   - Real-time image preview before upload

2. **Image URL Option**
   - Still available for external image URLs
   - Validates URL format

3. **Keep Current (Edit Only)**
   - Option to keep existing image when editing
   - No need to re-upload or re-enter URL

## How to Use

### Creating a New Product

1. Navigate to **Products > Create New Product**
2. Fill in product details (Name, Price, Description)
3. In the **Product Image** section, choose one of two options:
   - **Upload Image**: Click to select an image from your computer
     - Browse and select your image file
     - See a preview of your selected image
     - Click the X button to remove and select a different image
   - **Image URL**: Enter the URL of an online image

4. Click **Create Product** to save

### Editing an Existing Product

1. Navigate to **Products** and click **Edit** on any product
2. You'll see the current product image (if available)
3. Choose one of three options:
   - **Upload New Image**: Select a new image from your computer
   - **Image URL**: Enter a new image URL
   - **Keep Current**: Keep the existing image unchanged (default)

4. Click **Update Product** to save

## Technical Details

### File Storage
- Images are stored in: `wwwroot/images/products/`
- Each uploaded image gets a unique filename using GUID
- Example: `a1b2c3d4-e5f6-g7h8-i9j0-k1l2m3n4o5p6.jpg`

### Validation
- **File Types**: JPG, JPEG, PNG, GIF, WebP only
- **File Size**: Maximum 5MB
- **Client-side**: Preview and basic validation
- **Server-side**: Additional validation and security checks

### Image URLs
Uploaded images are accessible at:
```
https://yoursite.com/images/products/[unique-filename]
```

## Form Changes

### Create Form
```html
<form enctype="multipart/form-data">
  <!-- Option to choose between upload and URL -->
  <input type="radio" name="imageOption" value="upload">
  <input type="radio" name="imageOption" value="url">

  <!-- File upload section -->
  <input type="file" name="imageFile" accept="image/*">

  <!-- URL input section -->
  <input type="text" name="ImageUrl">
</form>
```

### Edit Form
Same as Create, plus:
```html
<!-- Additional option to keep current image -->
<input type="radio" name="imageOption" value="keep" checked>
```

## Security Features

1. **File Type Validation**: Only image files allowed
2. **File Size Limit**: 5MB maximum
3. **Unique Filenames**: Prevents overwriting existing files
4. **Server-side Validation**: Double-checks all uploads
5. **AntiForgeryToken**: Protects against CSRF attacks

## User Experience

### Visual Feedback
- ✅ Real-time image preview
- ✅ File size warnings
- ✅ Invalid file type alerts
- ✅ Remove/change image button
- ✅ Dark theme styling matching site design

### Responsive Design
- Works on desktop and mobile
- Touch-friendly buttons
- Responsive image previews

## Error Handling

The system handles various error scenarios:
- File too large → Alert message
- Invalid file type → Alert message
- Upload failure → Error message via TempData
- Missing file → Validation message

## Backend Implementation

### Controller Methods
```csharp
// Create with image upload
public async Task<IActionResult> Create(ProductDto productDto, IFormFile? imageFile)

// Edit with image upload
public async Task<IActionResult> Edit(int id, ProductDto productDto, IFormFile? imageFile)

// Save image helper
private async Task<string> SaveImageAsync(IFormFile imageFile)
```

### Image Processing Flow
1. User selects file or enters URL
2. Client-side preview (if file upload)
3. Form submission with file data
4. Server receives file
5. Validation checks
6. Save to wwwroot/images/products
7. Generate unique filename
8. Return relative URL path
9. Store URL in database via API

## Tips

1. **Best Image Sizes**: 
   - Recommended: 800x800 pixels or larger
   - Aspect ratio: 1:1 (square) works best for grid display

2. **File Formats**:
   - JPG: Best for photographs
   - PNG: Best for images with transparency
   - WebP: Best compression and quality balance

3. **Performance**:
   - Keep images under 1MB when possible
   - Optimize images before upload for best performance

## Future Enhancements

Potential features to add:
- [ ] Image cropping and resizing
- [ ] Multiple image upload per product
- [ ] Image optimization/compression
- [ ] Cloud storage integration (Azure Blob, AWS S3)
- [ ] Drag-and-drop upload
- [ ] Image gallery view
- [ ] Bulk image upload

## Troubleshooting

### Image won't upload
- Check file size (must be < 5MB)
- Verify file format (JPG, PNG, GIF, WebP only)
- Ensure wwwroot/images/products folder exists

### Image not displaying
- Check browser console for errors
- Verify image URL is correct
- Check file permissions on server

### Preview not showing
- Ensure JavaScript is enabled
- Check browser compatibility
- Try a different browser

## Browser Support
- Chrome: ✅ Full support
- Firefox: ✅ Full support
- Edge: ✅ Full support
- Safari: ✅ Full support
- Opera: ✅ Full support
